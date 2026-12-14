#!/usr/bin/env pwsh
<#
.SYNOPSIS
Smoke test of the published snotra executable over the MCP stdio protocol.

.DESCRIPTION
Starts the executable in an empty temporary directory (no .snotra.json, so no sources and no network),
sends initialize, notifications/initialized, tools/list and a tools/call of list_pages, then closes stdin.
Fails with a non-zero exit code and a message unless
  - every stdout line is a JSON-RPC object,
  - the tool list is exactly list_pages, search_docs and read_page,
  - the list_pages call is not an error,
  - the process exits with 0 within -ExitTimeoutSeconds after stdin closed.
Every read has a timeout, so a hanging server fails the run instead of blocking it.

.PARAMETER Executable
Path of the published executable.

.PARAMETER Url
Optional site URL passed as argument. It makes the server refresh in the background, which needs network;
a failed refresh is only logged to stderr and does not fail the smoke test.

.PARAMETER ReadTimeoutSeconds
Timeout of every read of a response line.

.PARAMETER ExitTimeoutSeconds
Time the process has to exit after stdin closed.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Executable,
    [string]$Url,
    [int]$ReadTimeoutSeconds = 20,
    [int]$ExitTimeoutSeconds = 5
)

$ErrorActionPreference = 'Stop'

$expectedTools = @('list_pages', 'read_page', 'search_docs')
$workDirectory = Join-Path ([System.IO.Path]::GetTempPath()) ("snotra-smoke-" + [guid]::NewGuid().ToString('N'))
$process = $null
$stderrTask = $null
$stdoutLines = [System.Collections.Generic.List[string]]::new()

function Format-Line {
    param([string]$Line)

    if ($Line.Length -le 300) { return $Line }
    return $Line.Substring(0, 300) + '...'
}

function Stop-Smoke {
    param([string]$Message)

    [Console]::Error.WriteLine("SMOKE FAILED: $Message")
    if ($stdoutLines.Count -gt 0) {
        [Console]::Error.WriteLine('stdout so far:')
        $stdoutLines | ForEach-Object { [Console]::Error.WriteLine("  $(Format-Line $_)") }
    }
    if ($process -and $process.HasExited -and $stderrTask -and $stderrTask.IsCompleted) {
        [Console]::Error.WriteLine("stderr: $($stderrTask.Result)")
    }
    exit 1
}

function Read-StdoutLine {
    param([string]$What)

    $task = $process.StandardOutput.ReadLineAsync()
    if (-not $task.Wait([TimeSpan]::FromSeconds($ReadTimeoutSeconds))) {
        Stop-Smoke "timed out after $ReadTimeoutSeconds s waiting for $What"
    }
    $line = $task.Result
    if ($null -ne $line) {
        $stdoutLines.Add($line)
    }
    return $line
}

function ConvertFrom-JsonRpcLine {
    param([string]$Line, [string]$What)

    if ($null -eq $Line) {
        Stop-Smoke "stdout closed while waiting for $What"
    }
    try {
        $message = $Line | ConvertFrom-Json -ErrorAction Stop
    }
    catch {
        Stop-Smoke "stdout line is not JSON ($What): $(Format-Line $Line)"
    }
    if ($message -isnot [pscustomobject] -or $message.jsonrpc -ne '2.0') {
        Stop-Smoke "stdout line is not a JSON-RPC object ($What): $(Format-Line $Line)"
    }
    return $message
}

# The server answers requests concurrently, so responses may arrive in any order: collect them by id.
function Read-Responses {
    param([int[]]$Ids)

    $responses = @{}
    while ($responses.Count -lt $Ids.Count) {
        $message = ConvertFrom-JsonRpcLine (Read-StdoutLine "the responses with ids $($Ids -join ', ')") 'a response'
        if ($Ids -notcontains $message.id) {
            Stop-Smoke "unexpected message: $(Format-Line $stdoutLines[-1])"
        }
        if ($null -ne $message.error) {
            Stop-Smoke "response $($message.id) is a JSON-RPC error: $($message.error | ConvertTo-Json -Compress)"
        }
        $responses[[int]$message.id] = $message
    }
    return $responses
}

try {
    $resolved = Resolve-Path -LiteralPath $Executable -ErrorAction SilentlyContinue
    if (-not $resolved) {
        Stop-Smoke "executable not found: $Executable"
    }

    New-Item -ItemType Directory -Path $workDirectory | Out-Null

    $startInfo = [System.Diagnostics.ProcessStartInfo]::new($resolved.Path)
    $startInfo.WorkingDirectory = $workDirectory
    $startInfo.RedirectStandardInput = $true
    $startInfo.RedirectStandardOutput = $true
    $startInfo.RedirectStandardError = $true
    $startInfo.UseShellExecute = $false
    $startInfo.Environment['SNOTRA_HOME'] = Join-Path $workDirectory 'home'
    if ($Url) {
        $startInfo.ArgumentList.Add($Url)
    }

    $process = [System.Diagnostics.Process]::Start($startInfo)
    $stderrTask = $process.StandardError.ReadToEndAsync()

    $initialize = '{"jsonrpc":"2.0","id":1,"method":"initialize","params":{"protocolVersion":"2025-06-18","capabilities":{},"clientInfo":{"name":"smoke","version":"1"}}}'
    $initialized = '{"jsonrpc":"2.0","method":"notifications/initialized"}'
    $listTools = '{"jsonrpc":"2.0","id":2,"method":"tools/list"}'
    $callListPages = '{"jsonrpc":"2.0","id":3,"method":"tools/call","params":{"name":"list_pages","arguments":{}}}'

    foreach ($request in @($initialize, $initialized, $listTools, $callListPages)) {
        $process.StandardInput.WriteLine($request)
    }
    $process.StandardInput.Flush()

    $responses = Read-Responses 1, 2, 3
    $initializeResponse = $responses[1]
    $serverName = $initializeResponse.result.serverInfo.name
    if ($serverName -ne 'Snotra') {
        Stop-Smoke "initialize: serverInfo.name is '$serverName', expected 'Snotra'"
    }

    $toolsResponse = $responses[2]
    $names = @($toolsResponse.result.tools | ForEach-Object { $_.name } | Sort-Object)
    if (($names -join ',') -ne ($expectedTools -join ',')) {
        Stop-Smoke "tools/list: got [$($names -join ', ')], expected [$($expectedTools -join ', ')]"
    }

    $callResponse = $responses[3]
    if ($callResponse.result.isError -eq $true) {
        Stop-Smoke "tools/call list_pages is an error: $($callResponse.result | ConvertTo-Json -Compress -Depth 5)"
    }
    if (-not $callResponse.result.content -or -not $callResponse.result.content[0].text) {
        Stop-Smoke 'tools/call list_pages returned no text content'
    }

    $process.StandardInput.Close()

    if (-not $process.WaitForExit([TimeSpan]::FromSeconds($ExitTimeoutSeconds))) {
        $process.Kill($true)
        Stop-Smoke "the process did not exit within $ExitTimeoutSeconds s after stdin closed"
    }

    # Whatever is left on stdout must be JSON-RPC too.
    while ($null -ne ($line = Read-StdoutLine 'the end of stdout')) {
        $null = ConvertFrom-JsonRpcLine $line 'a trailing stdout line'
    }

    if ($process.ExitCode -ne 0) {
        Stop-Smoke "exit code $($process.ExitCode), expected 0"
    }

    Write-Host "SMOKE OK: Snotra $($initializeResponse.result.serverInfo.version), $($stdoutLines.Count) JSON-RPC lines, tools [$($names -join ', ')], list_pages ok, exit code 0"
}
finally {
    if ($process -and -not $process.HasExited) {
        $process.Kill($true)
    }
    if ($process) {
        $process.Dispose()
    }
    Remove-Item -LiteralPath $workDirectory -Recurse -Force -ErrorAction SilentlyContinue
}
