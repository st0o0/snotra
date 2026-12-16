// Computes the tables and verdicts of one task set from the harness usage data, the grader output and the id maps.
//
// node report.js <transcript.jsonl> <BENCHMARK-PLAN.md> <state.json> <llms|docfx> <runs per cell> <model> <out.md> [<subagents dir>]
//
// state.json: { "maps": { "<task>": { "<id>": "bench-<task>-<arm>-<run>[-repeat]" } },   written by grader-prompt.js
//               "excluded": ["D04 web 1"],                                                 runs excluded for good
//               "notGraded": ["T06 web 1 1"] }                                             <task> <arm> <run> <criterion>
// Writes the verdict table, the per-arm summary, the per-task table and the stability table to <out.md> and the
// appendix to <out>-appendix.md. Prints "no problems" or every inconsistency it found; it never fills a gap.
const fs = require('fs');
const path = require('path');

const [, , transcriptPath, planPath, statePath, set, runsArg, model, outPath, subagentsDir] = process.argv;
const runs = Number(runsArg);
if (!outPath || !['llms', 'docfx'].includes(set) || !Number.isInteger(runs) || runs < 1 || runs > 5) {
  console.error('usage: node report.js <transcript.jsonl> <plan.md> <state.json> <llms|docfx> <runs 1-5> <model> <out.md>');
  process.exit(2);
}

const text = fs.readFileSync(transcriptPath, 'utf8');
const planLines = fs.readFileSync(planPath, 'utf8').split(/\r?\n/);
const state = JSON.parse(fs.readFileSync(statePath, 'utf8'));
const maps = state.maps || {};
const excluded = new Set(state.excluded || []);
const notGraded = new Set(state.notGraded || []);
const arms = ['none', 'web', 'snotra'];
const prefix = set === 'llms' ? 'T' : 'D';
const problems = [];

// Tasks, rubrics and the kind or area column come from the plan.
const plan = {};
const tasks = [];
planLines.forEach((line, start) => {
  const head = new RegExp('^### (' + prefix + '\\d\\d) - ').exec(line);
  if (!head) return;
  const next = planLines.findIndex((l, i) => i > start && l.startsWith('### '));
  const section = planLines.slice(start, next < 0 ? planLines.length : next);
  const rubricStart = section.findIndex((l) => l.startsWith('Rubric:'));
  const row = planLines.find((l) => l.startsWith('| ' + head[1] + ' | '));
  tasks.push(head[1]);
  plan[head[1]] = {
    kind: row ? row.split('|')[2].trim() : '',
    rubric: rubricStart < 0 ? [] : section.slice(rubricStart + 1).filter((l) => /^\d+\. /.test(l)),
  };
});
if (tasks.length === 0) problems.push('no task of the set ' + set + ' found in the plan');

// Usage: the last notification per subject wins (an earlier run of the same session may have used the name).
const usage = {};
const usageRe = /Agent \\"Benchmark ([TD]\d\d) (none|web|snotra) (\d)( repeat)?\\" finished[\s\S]{0,1500}?<subagent_tokens>(\d+)<\/subagent_tokens><tool_uses>(\d+)<\/tool_uses>/g;
let m;
while ((m = usageRe.exec(text))) {
  usage[m[1] + ' ' + m[2] + ' ' + m[3] + (m[4] ? ' repeat' : '')] = { tokens: Number(m[5]), calls: Number(m[6]) };
}

function graderBody(name) {
  const re = new RegExp('"content":"<agent-message from=\\\\"' + name + '\\\\">((?:[^"\\\\]|\\\\.)*)"', 'g');
  let body = null;
  let g;
  while ((g = re.exec(text))) body = JSON.parse('"' + g[1] + '"');
  return body;
}

// Which subject stands for a run: the repeat when the map names one.
const subjects = {};
for (const task of tasks) {
  subjects[task] = {};
  const map = maps[task];
  if (!map) {
    problems.push('no grader map for ' + task);
    continue;
  }
  for (const id of Object.keys(map)) {
    const s = new RegExp('^bench-' + task + '-(none|web|snotra)-(\\d)(-repeat)?$').exec(map[id]);
    if (!s) {
      problems.push(task + ': id ' + id + ' maps to ' + map[id] + ', which is not a subject of the task');
      continue;
    }
    const key = s[1] + ' ' + s[2];
    if (subjects[task][key]) problems.push(task + ' ' + key + ': two answers in the grader map');
    subjects[task][key] = { id, repeat: Boolean(s[3]), grades: [] };
  }
}

for (const task of tasks) {
  const body = graderBody('grade-' + task);
  if (body === null) {
    problems.push('no grader output for ' + task);
    continue;
  }
  const byId = {};
  for (const key of Object.keys(subjects[task])) byId[subjects[task][key].id] = { key, subject: subjects[task][key] };
  for (const raw of body.split('\n')) {
    const g = /^\s*([A-O]) \| (\d) \| (met|not met) \| (.*)$/.exec(raw);
    if (!g) continue;
    const target = byId[g[1]];
    if (!target) {
      problems.push(task + ': grade line for id ' + g[1] + ', which has no mapping');
      continue;
    }
    const criterion = Number(g[2]);
    if (target.subject.grades.some((x) => x.criterion === criterion)) {
      problems.push(task + ' ' + target.key + ': criterion ' + criterion + ' graded twice');
      continue;
    }
    const skip = notGraded.has(task + ' ' + target.key + ' ' + criterion);
    target.subject.grades.push({ criterion, verdict: skip ? 'not graded' : g[3], reason: g[4].trim() });
  }
}

const cells = {};
const armTotals = {};
for (const arm of arms) armTotals[arm] = { met: 0, total: 0, tokens: [], calls: [], runs: 0 };
const usedUsage = [];
for (const task of tasks) {
  cells[task] = {};
  const criteria = plan[task].rubric.length;
  for (const arm of arms) {
    const cell = { met: 0, total: 0, tokens: [], calls: [], full: 0, graded: 0 };
    for (let run = 1; run <= runs; run++) {
      const key = task + ' ' + arm + ' ' + run;
      const subject = subjects[task][arm + ' ' + run];
      if (excluded.has(key)) {
        if (subject) problems.push(key + ': excluded in the state file but present in the grader map');
        continue;
      }
      if (!subject) {
        problems.push(key + ': neither graded nor excluded');
        continue;
      }
      const usageKey = key + (subject.repeat ? ' repeat' : '');
      const u = usage[usageKey];
      if (!u) problems.push('no usage for ' + usageKey);
      else {
        cell.tokens.push(u.tokens);
        cell.calls.push(u.calls);
        usedUsage.push('USAGE ' + usageKey + ': ' + u.tokens + ' tokens, ' + u.calls + ' tool calls');
      }
      if (subject.grades.length !== criteria) problems.push(key + ': ' + subject.grades.length + ' grade lines, expected ' + criteria);
      const counted = subject.grades.filter((x) => x.verdict !== 'not graded');
      const met = counted.filter((x) => x.verdict === 'met').length;
      cell.met += met;
      cell.total += counted.length;
      cell.graded++;
      if (met === criteria) cell.full++;
    }
    cells[task][arm] = cell;
    const t = armTotals[arm];
    t.met += cell.met;
    t.total += cell.total;
    t.runs += cell.graded;
    t.tokens.push(...cell.tokens);
    t.calls.push(...cell.calls);
  }
}
for (const key of excluded) {
  if (!tasks.includes(key.split(' ')[0])) continue;
  if (!/^[TD]\d\d (none|web|snotra) \d$/.test(key)) problems.push('excluded entry not understood: ' + key);
}

const mean = (xs) => (xs.length === 0 ? NaN : xs.reduce((a, b) => a + b, 0) / xs.length);
const whole = (x) => (Number.isNaN(x) ? 'n/a' : String(Math.round(x)));
const one = (x) => (Number.isNaN(x) ? 'n/a' : x.toFixed(1));
const share = (arm) => armTotals[arm].met / armTotals[arm].total;
const tokens = (arm) => mean(armTotals[arm].tokens);

// Decision rule of the plan: sums when the denominators are equal, shares otherwise.
function criteria(a, b) {
  const same = armTotals[a].total === armTotals[b].total;
  return same ? [armTotals[a].met, armTotals[b].met, true] : [share(a), share(b), false];
}
const [sW, cW, sameWeb] = criteria('snotra', 'web');
const vsWeb = sW > cW || (sW === cW && tokens('snotra') < tokens('web')) ? 'adds value' : 'no measured value';
const [sN, cN, sameNone] = criteria('snotra', 'none');
const vsNone = sN > cN ? 'adds value' : 'no measured value';
const sample = model + ', ' + tasks.length + ' tasks, ' + runs + ' run(s) per cell';

let out = '## Verdict - set ' + set + '\n\n';
out += '| Comparison | Verdict | Sample |\n|------------|---------|--------|\n';
out += '| snotra vs web | ' + vsWeb + ' | ' + sample + ' |\n';
out += '| snotra vs none | ' + vsNone + ' | ' + sample + ' |\n\n';
out += 'Remarks: <one line, interpretation only>\n\n';
out += '## Per-arm summary - set ' + set + '\n\n';
out += '| Arm | Criteria met | Share | Mean tokens | Mean tool calls | Tokens minus none |\n';
out += '|-----|--------------|-------|-------------|-----------------|-------------------|\n';
for (const arm of arms) {
  const t = armTotals[arm];
  out += `| ${arm} | ${t.met}/${t.total} | ${(share(arm) * 100).toFixed(1)}% | ${whole(tokens(arm))} | ${one(mean(t.calls))} | ${whole(tokens(arm) - tokens('none'))} |\n`;
}
out += '\n## Per-task results\n\n';
const column = set === 'llms' ? 'Kind' : 'Area';
out += `| Task | ${column} | none (met/total, tokens, calls) | web (met/total, tokens, calls) | snotra (met/total, tokens, calls) |\n`;
out += '|------|------|---------------------------------|--------------------------------|-----------------------------------|\n';
for (const task of tasks) {
  const c = arms.map((arm) => {
    const x = cells[task][arm];
    return x.graded === 0 ? 'excluded' : `${x.met}/${x.total}, ${whole(mean(x.tokens))}, ${one(mean(x.calls))}`;
  });
  out += `| ${task} | ${plan[task].kind} | ${c[0]} | ${c[1]} | ${c[2]} |\n`;
}
if (runs > 1) {
  out += '\n## Stability - set ' + set + '\n\n';
  out += 'Per task and arm, the number of graded runs in which every criterion of the task was met, out of the graded runs. This table is information only and does not enter the verdict.\n\n';
  out += '| Task | none | web | snotra |\n|------|------|-----|--------|\n';
  for (const task of tasks) {
    out += `| ${task} | ${arms.map((arm) => cells[task][arm].full + '/' + cells[task][arm].graded).join(' | ')} |\n`;
  }
}

let appendix = '\n## Appendix: grader output\n';
for (const task of tasks) {
  appendix += `\n### ${task}\n\nRubric:\n\n${plan[task].rubric.join('\n')}\n\n`;
  appendix += '| Arm | Run | Criterion | Grade | Reason |\n|-----|-----|-----------|-------|--------|\n';
  for (const arm of arms) {
    for (let run = 1; run <= runs; run++) {
      const subject = subjects[task][arm + ' ' + run];
      if (!subject || excluded.has(task + ' ' + arm + ' ' + run)) continue;
      for (const g of subject.grades.slice().sort((a, b) => a.criterion - b.criterion)) {
        appendix += `| ${arm} | ${run} | ${g.criterion} | ${g.verdict} | ${g.reason.replace(/\|/g, '\\|')} |\n`;
      }
    }
  }
}

// Cost detail from the subagent transcripts, when their folder is given: model calls, output tokens and the tokens
// processed over all calls of a run. Information only; it never enters a verdict.
if (subagentsDir) {
  const latest = {};
  for (const file of fs.readdirSync(subagentsDir).filter((f) => f.endsWith('.meta.json'))) {
    let name;
    try {
      name = JSON.parse(fs.readFileSync(path.join(subagentsDir, file), 'utf8')).name;
    } catch {
      continue;
    }
    const transcript = path.join(subagentsDir, file.replace('.meta.json', '.jsonl'));
    if (!name || !fs.existsSync(transcript)) continue;
    const time = fs.statSync(transcript).mtimeMs;
    if (!latest[name] || latest[name].time < time) latest[name] = { transcript, time };
  }
  const detail = {};
  for (const arm of arms) detail[arm] = { calls: [], output: [], processed: [] };
  for (const task of tasks) {
    for (const key of Object.keys(subjects[task])) {
      const [arm, run] = key.split(' ');
      if (excluded.has(task + ' ' + arm + ' ' + run)) continue;
      const name = 'bench-' + task + '-' + arm + '-' + run + (subjects[task][key].repeat ? '-repeat' : '');
      if (!latest[name]) {
        problems.push('no subagent transcript for ' + name);
        continue;
      }
      const seen = new Set();
      let calls = 0;
      let output = 0;
      let processed = 0;
      for (const line of fs.readFileSync(latest[name].transcript, 'utf8').split('\n')) {
        if (!line.includes('"usage"')) continue;
        let entry;
        try {
          entry = JSON.parse(line);
        } catch {
          continue;
        }
        const message = entry.message;
        if (entry.type !== 'assistant' || !message || !message.usage || seen.has(message.id)) continue;
        seen.add(message.id);
        const u = message.usage;
        const context = (u.input_tokens || 0) + (u.cache_creation_input_tokens || 0) + (u.cache_read_input_tokens || 0);
        calls++;
        output += u.output_tokens || 0;
        processed += context + (u.output_tokens || 0);
      }
      if (calls === 0) {
        problems.push('no usage in the subagent transcript of ' + name);
        continue;
      }
      detail[arm].calls.push(calls);
      detail[arm].output.push(output);
      detail[arm].processed.push(processed);
    }
  }
  out += '\n## Cost detail - set ' + set + '\n\n';
  out += 'From the transcripts of the subjects, means per run. Model calls are the requests a run made; tokens processed are the context and the output of every call added up, which is what a run costs before prompt caching. Information only, not part of the verdict.\n\n';
  out += '| Arm | Model calls | Output tokens | Tokens processed |\n|-----|-------------|---------------|------------------|\n';
  for (const arm of arms) {
    out += `| ${arm} | ${one(mean(detail[arm].calls))} | ${whole(mean(detail[arm].output))} | ${whole(mean(detail[arm].processed))} |\n`;
  }
}

fs.writeFileSync(outPath, out);
fs.writeFileSync(outPath.replace(/\.md$/, '') + '-appendix.md', appendix);

console.log(problems.length ? 'PROBLEMS:\n' + problems.join('\n') : 'no problems');
console.log('');
console.log(out);
for (const arm of arms) {
  const t = armTotals[arm];
  console.log(`RUNS ${arm}: ${t.runs} graded, denominator ${t.total}, token values ${t.tokens.length}, tool-call values ${t.calls.length}`);
}
console.log('DENOMINATORS snotra/web ' + (sameWeb ? 'equal, sums compared' : 'differ, shares compared') + '; snotra/none ' + (sameNone ? 'equal, sums compared' : 'differ, shares compared'));
// Per-run usage for the consistency check against the subjects' own tool-call lists.
for (const line of usedUsage) console.log(line);
