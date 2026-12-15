// Builds the blind grader prompt of one task from the plan and the verbatim replies of the subjects.
//
// node grader-prompt.js <transcript.jsonl> <BENCHMARK-PLAN.md> <state.json> <out dir> <task id> <subject name>...
//
// A subject name is the Agent name of the run to grade: bench-<task>-<arm>-<run>, or
// bench-<task>-<arm>-<run>-repeat for the repeat of a discarded run. Name only the runs that are graded.
// The order of the answers is drawn at random here; the mapping of ids to subjects goes to the state file
// under maps.<task> and is not printed. The prompt is written to <out dir>/grade-<task>.md.
const fs = require('fs');
const path = require('path');
const crypto = require('crypto');

const [, , transcriptPath, planPath, statePath, outDir, task, ...names] = process.argv;
if (!task || names.length === 0) {
  console.error('usage: node grader-prompt.js <transcript.jsonl> <plan.md> <state.json> <out dir> <task id> <subject name>...');
  process.exit(2);
}

function fail(message) {
  console.error('ERROR: ' + message);
  process.exit(1);
}

const ids = 'ABCDEFGHIJKLMNO';
if (names.length > ids.length) fail('at most ' + ids.length + ' answers per task');
if (new Set(names).size !== names.length) fail('a subject is named twice');
const nameRe = new RegExp('^bench-' + task + '-(none|web|snotra)-(\\d)(-repeat)?$');
const seen = new Set();
for (const name of names) {
  const m = nameRe.exec(name);
  if (!m) fail('not a subject of ' + task + ': ' + name);
  if (seen.has(m[1] + m[2])) fail('run named twice (original and repeat): ' + task + ' ' + m[1] + ' ' + m[2]);
  seen.add(m[1] + m[2]);
}

const state = fs.existsSync(statePath) ? JSON.parse(fs.readFileSync(statePath, 'utf8')) : {};
state.maps = state.maps || {};
state.excluded = state.excluded || [];
state.notGraded = state.notGraded || [];
if (state.maps[task]) fail('the state file already holds a map for ' + task + '; a rerun of the grader uses the existing prompt file');

const planLines = fs.readFileSync(planPath, 'utf8').split(/\r?\n/);
const start = planLines.findIndex((l) => l.startsWith('### ' + task + ' '));
if (start < 0) fail('task ' + task + ' is not in the plan');
const next = planLines.findIndex((l, i) => i > start && l.startsWith('### '));
const section = planLines.slice(start, next < 0 ? planLines.length : next);
const promptLine = section.find((l) => l.startsWith('> '));
const rubricStart = section.findIndex((l) => l.startsWith('Rubric:'));
const rubric = rubricStart < 0 ? [] : section.slice(rubricStart + 1).filter((l) => /^\d+\. /.test(l));
if (!promptLine || rubric.length === 0) fail('task ' + task + ' has no prompt or no rubric in the plan');

const text = fs.readFileSync(transcriptPath, 'utf8');
const answers = [];
const notes = [];
for (const name of names) {
  // The last reply under a name wins: an earlier benchmark run of the same session may have used the name.
  const re = new RegExp('"content":"<agent-message from=\\\\"' + name + '\\\\">((?:[^"\\\\]|\\\\.)*)"', 'g');
  let withHeading = null;
  let any = null;
  let m;
  while ((m = re.exec(text))) {
    const candidate = JSON.parse('"' + m[1] + '"');
    any = candidate;
    if (candidate.includes('## Answer')) withHeading = candidate;
  }
  if (any === null) fail('no reply found for ' + name);
  let body = withHeading === null ? any : withHeading;
  if (withHeading === null) notes.push(name + ': reply has no "## Answer" heading, the whole reply is the answer');
  else body = body.slice(body.indexOf('## Answer') + '## Answer'.length);
  body = body
    .replace(/<\/agent-message>[\s\S]*$/, '')
    .split('\n')
    .map((l) => l.replace(/^ {2}/, ''))
    .join('\n');
  const tools = body.lastIndexOf('## Tool calls');
  if (tools >= 0) body = body.slice(0, tools);
  else notes.push(name + ': reply has no "## Tool calls" list');
  body = body.trim();
  if (body === '') fail('empty answer for ' + name);
  answers.push({ name, body });
}

for (let i = answers.length - 1; i > 0; i--) {
  const j = crypto.randomInt(i + 1);
  [answers[i], answers[j]] = [answers[j], answers[i]];
}

let out =
  'You grade answers to one development task against a fixed rubric. Judge each criterion only from the text of the answer. Do not use tools. Do not look up documentation. Do not grade quality in general; grade only the criteria.\n\n' +
  'Different spellings of the same value are the same value: the HOCON booleans `on`, `true` and `yes` are equal, and so are `off`, `false` and `no`; a duration or a size with the same amount in another notation is equal (`20s` and `20 seconds`, `16k` and `16kb`). Nothing else is equivalent. Apply each criterion the same way to every answer.\n\n' +
  'Task given to the answerers:\n' +
  promptLine.slice(2) +
  '\n\n' +
  'Rubric (judge each criterion separately; met only if the answer text shows it, not if it is merely implied):\n' +
  rubric.join('\n') +
  '\n\n' +
  'Answers (ids are opaque; the order is random):\n\n';
answers.forEach((a, i) => {
  out += '### Answer ' + ids[i] + '\n' + a.body + '\n\n';
});
out +=
  'Reply with exactly one line per answer and criterion, in this format, and nothing else:\n\n' +
  '<answer id> | <criterion number> | met | <one-line reason>\n' +
  '<answer id> | <criterion number> | not met | <one-line reason>\n';

const outPath = path.join(outDir, 'grade-' + task + '.md');
fs.mkdirSync(outDir, { recursive: true });
fs.writeFileSync(outPath, out);
state.maps[task] = {};
answers.forEach((a, i) => {
  state.maps[task][ids[i]] = a.name;
});
fs.writeFileSync(statePath, JSON.stringify(state, null, 2) + '\n');

for (const note of notes) console.log('NOTE ' + note);
console.log(task + ': ' + answers.length + ' answers, ' + rubric.length + ' criteria, ' + answers.length * rubric.length + ' grade lines expected, prompt ' + outPath);
