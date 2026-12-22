// Entrypoint for the user's default Codex profile. No separate profile, auto-start or forced exit.
import {readFile} from 'node:fs/promises';
import {spawnSync} from 'node:child_process';
import {activateClient,hasPackage,packageName,registeredEntry} from './windows-package.mjs';
import {fileURLToPath} from 'node:url';
import path from 'node:path';
import net from 'node:net';
import assert from 'node:assert/strict';

const root=fileURLToPath(new URL('../../',import.meta.url));
// Both default-profile launchers share the same window and startup checks.
const theme=process.argv.includes('--firefly')?'firefly-afterflare':'talos-night';
const regular=['studio/scripts/theme.mjs','use',theme];
const normalize=p=>path.win32.normalize(p).toLowerCase();
function plan(app,rows,portFree,checkIdentity=hasPackage){
 const owners=rows.filter(r=>r.executable&&normalize(r.executable)===normalize(app)&&!/(?:^|\s)--type=/.test(r.command));
 const other=owners.filter(r=>r.command.includes('--user-data-dir'));
 if(other.some(r=>r.command.includes('TalosNightProfile')||/--remote-debugging-port=9335\b/.test(r.command)))return 'other-profile';
 const defaults=owners.filter(r=>!r.command.includes('--user-data-dir'));
 if(defaults.length>1)return 'quit-once';
 const main=defaults[0];
 if(main){
   if(!checkIdentity(app,main.pid))return 'missing-identity';
   if(/chatgpt-desktop\.exe(?:"|\s|$)/i.test(main.command))return 'quit-once';
   return /--remote-debugging-port=9335\b/.test(main.command)?'resume':'quit-once';
 }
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
 assert.equal(plan(app,[row('ChatGPT.exe')],true,()=>true),'quit-once');
 assert.equal(plan(app,[row('ChatGPT.exe --remote-debugging-port=9335')],false,()=>true),'resume');
 assert.equal(plan(app,[row('ChatGPT.exe --remote-debugging-port=9335')],false,()=>false),'missing-identity');
 assert.equal(plan(app,[row('ChatGPT.exe')],true,()=>false),'missing-identity');
 assert.equal(packageName(app),undefined);
 const full='OpenAI.Codex_26.1.1.0_x64__2p2nqsd0c76g0';
 assert.equal(packageName('C:/Program Files/WindowsApps/'+full+'/app/ChatGPT.exe'),full);
 assert.equal(packageName('C:/WindowsApps/'+full.replace('2p2nqsd0c76g0','other')+'/app/ChatGPT.exe'),undefined);
 assert.equal(plan(app,[row('ChatGPT.exe --user-data-dir=TalosNightProfile --remote-debugging-port=9335')],false),'other-profile');
 assert.equal(plan(app,[row('ChatGPT.exe --type=renderer')],true),'start');
 assert.equal(plan(app,[row('ChatGPT.exe'),row('ChatGPT.exe --user-data-dir=TalosNightProfile')],false),'other-profile');
 assert.deepEqual(regular,['studio/scripts/theme.mjs','use',process.argv.includes('--firefly')?'firefly-afterflare':'talos-night']);
 assert.equal(plan(app,[row('chatgpt-desktop.exe --remote-debugging-port=9335')],false,()=>true),'quit-once');
 assert.equal(plan(app,[row('ChatGPT.exe --remote-debugging-port=9335'),row('ChatGPT.exe type=click&tag=1')],false,()=>true),'quit-once');
 assert.equal(registeredEntry('C:/Program Files/WindowsApps/'+full+'/app/ChatGPT.exe'),'OpenAI.Codex_2p2nqsd0c76g0!App');
 console.log('16 startup checks passed');
}
async function launch(){
 const {findOfficialApp,processRows}=await import('./platform-runtime.mjs');
 const {loadTheme}=await import('./theme-core.mjs');
 // An older start-theme script can still start the unpackaged executable.
 const startup=await readFile(new URL('./start-theme.mjs',import.meta.url),'utf8');
 if(!startup.includes('./windows-package.mjs'))return 23;
 await loadTheme(theme);
 const app=await findOfficialApp({explicitPath:process.env.CODEX_THEME_STUDIO_APP_PATH});
 let action;
 try {
   registeredEntry(app);
   action=plan(app,processRows(),await freePort());
 } catch {return 27}
 if(process.argv.includes('--check')){console.log(JSON.stringify({app,action,theme,profile:'default',entry:registeredEntry(app)}));return 0}
 if(action==='missing-identity')return 26;
 if(action==='other-profile'||action==='quit-once')return 20;
 if(action==='busy')return 21;
 if(action==='resume'){
   // The signed client handles a second invocation by showing the existing default session.
   try {await activateClient(app,[])} catch {return 27}
   await new Promise(resolve=>setTimeout(resolve,750));
 }
 const result=spawnSync(process.execPath,regular,{cwd:root,windowsHide:true,stdio:'ignore',
   env:{...process.env,CTS_REQUIRE_PACKAGE:'1',CODEX_THEME_STUDIO_APP_PATH:app}});
 return result.status===0?0:22;
}
if(process.argv.includes('--self-test'))selftest();
else process.exitCode=await launch().catch(()=>23);

