// Opens a scene in headless Edge, waits until it has finished drawing, and saves its canvas as a PNG.
// Usage: node render.mjs <work folder> <page.html> <out.png> [<page.html> <out.png> ...]
import { spawn } from 'node:child_process';
import fs from 'node:fs'; import path from 'node:path'; import { pathToFileURL } from 'node:url';
const [work, ...args] = process.argv.slice(2), sleep = ms => new Promise(r => setTimeout(r, ms));
const profile = path.join(work, 'profile-' + Date.now()), portFile = path.join(profile, 'DevToolsActivePort');
spawn('C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', ['--headless=new', '--disable-gpu', '--no-first-run',
  '--allow-file-access-from-files', '--remote-debugging-port=0', '--user-data-dir=' + profile, 'about:blank'], { stdio: 'ignore' });
for (let i = 0; !fs.existsSync(portFile) && i < 100; i++) await sleep(100);
await sleep(200);
const [port, wsPath] = fs.readFileSync(portFile, 'utf8').trim().split('\n');
const ws = new WebSocket(`ws://127.0.0.1:${port}${wsPath}`); await new Promise((ok, no) => { ws.onopen = ok; ws.onerror = no; });
let id = 0; const wait = new Map();
ws.onmessage = m => { const d = JSON.parse(m.data); if (wait.has(d.id)) { wait.get(d.id)(d); wait.delete(d.id); } };
const send = (method, params = {}, sessionId) => new Promise(ok => { wait.set(++id, ok); ws.send(JSON.stringify({ id, method, params, sessionId })); });
let failed = false;
try {
  await Promise.all(Array.from({ length: args.length / 2 }, async (_, n) => {
    const { result: { targetId } } = await send('Target.createTarget', { url: pathToFileURL(path.resolve(args[n * 2])).href });
    const { result: { sessionId } } = await send('Target.attachToTarget', { targetId, flatten: true });
    const js = async e => { const r = (await send('Runtime.evaluate', { expression: e, awaitPromise: true, returnByValue: true }, sessionId)).result; if (r.exceptionDetails) throw new Error(r.exceptionDetails.exception?.description || r.exceptionDetails.text); return r.result.value; };
    for (let i = 0; !(await js('!!window.scene')); i++) { if (i > 50) throw new Error(args[n * 2] + ' did not load'); await sleep(100); }
    await js('scene');
    fs.writeFileSync(args[n * 2 + 1], Buffer.from((await js(`document.getElementById('c').toDataURL('image/png')`)).split(',')[1], 'base64'));
  }));
} catch (e) { console.error(e.message); failed = true; }
send('Browser.close'); await sleep(500); process.exit(failed ? 1 : 0);
