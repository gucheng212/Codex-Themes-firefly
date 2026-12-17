// Entrypoint for the user's default Codex profile. No separate profile, auto-start or forced exit.
import {findOfficialApp, processRows} from './platform-runtime.mjs';
import {loadTheme} from './theme-core.mjs';
import {spawn,spawnSync} from 'node:child_process';
import {fileURLToPath} from 'node:url';
import path from 'node:path';
import net from 'node:net';
import assert from 'node:assert/strict';

const root=fileURLToPath(new URL('../../',import.meta.url));
// Both default-profile launchers share the same window and startup checks.
const theme=process.argv.includes('--firefly')?'firefly-afterflare':'talos-night';
const regular=['studio/scripts/theme.mjs','use',theme];
const normalize=p=>path.win32.normalize(p).toLowerCase();
function plan(app,rows,portFree){
 const owners=rows.filter(r=>r.executable&&normalize(r.executable)===normalize(app)&&!/(?:^|\s)--type=/.test(r.command));
 const other=owners.filter(r=>r.command.includes('--user-data-dir'));
 if(other.some(r=>r.command.includes('TalosNightProfile')||/--remote-debugging-port=9335\b/.test(r.command)))return 'other-profile';
 const main=owners.find(r=>!r.command.includes('--user-data-dir'));
 if(main)return /--remote-debugging-port=9335\b/.test(main.command)?'resume':'quit-once';
 return portFree?'start':'busy';
}
function freePort(){
 return new Promise(resolve=>{
  const s=net.createServer();
  s.once('error',()=>resolve(false));
  s.listen(9335,'127.0.0.1',()=>s.close(()=>resolve(true)));
 });
}
function selftest(){
 const app='C:\\Apps\\ChatGPT.exe',row=command=>({executable:app,command});
 assert.equal(plan(app,[],true),'start');
 assert.equal(plan(app,[],false),'busy');
 assert.equal(plan(app,[row('ChatGPT.exe')],true),'quit-once');
 assert.equal(plan(app,[row('ChatGPT.exe --remote-debugging-port=9335')],false),'resume');
 assert.equal(plan(app,[row('ChatGPT.exe --user-data-dir=TalosNightProfile --remote-debugging-port=9335')],false),'other-profile');
 assert.equal(plan(app,[row('ChatGPT.exe --type=renderer')],true),'start');
 assert.equal(plan(app,[row('ChatGPT.exe'),row('ChatGPT.exe --user-data-dir=TalosNightProfile')],false),'other-profile');
 assert.deepEqual(regular,['studio/scripts/theme.mjs','use',process.argv.includes('--firefly')?'firefly-afterflare':'talos-night']);
 console.log('8 startup checks passed');
}
async function launch(){
 await loadTheme(theme);
 const app=await findOfficialApp({explicitPath:process.env.CODEX_THEME_STUDIO_APP_PATH});
 const action=plan(app,processRows(),await freePort());
 if(process.argv.includes('--check')){console.log(JSON.stringify({app,action,theme,profile:'default'}));return 0}
 if(action==='other-profile'||action==='quit-once')return 20;
 if(action==='busy')return 21;
 if(action==='resume'){
   // The signed client handles a second invocation by showing the existing default session.
   const open=spawn(app,[],{detached:true,stdio:'ignore'});
   await new Promise((ok,fail)=>{open.once('spawn',ok);open.once('error',fail)});
   open.unref();
   await new Promise(resolve=>setTimeout(resolve,750));
 }
 const result=spawnSync(process.execPath,regular,{cwd:root,windowsHide:true,stdio:'ignore'});
 return result.status===0?0:22;
}
if(process.argv.includes('--self-test'))selftest();
else process.exitCode=await launch().catch(()=>23);

