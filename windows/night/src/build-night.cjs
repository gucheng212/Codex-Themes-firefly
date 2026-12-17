// Run with Node.js on Windows. No npm packages required.
const fs=require('node:fs'), path=require('node:path'), os=require('node:os');
const {execFileSync}=require('node:child_process');
const assert=require('node:assert/strict');
const compiler=path.join(process.env.SystemRoot,'Microsoft.NET','Framework64','v4.0.30319','csc.exe');
const ps=path.join(process.env.SystemRoot,'System32','WindowsPowerShell','v1.0','powershell.exe');
const test=process.argv.includes('--test');
const staging=process.argv.includes('--stage');
const options={cwd:__dirname,windowsHide:true,stdio:'inherit'};
const args=['/nologo','/codepage:65001','/optimize+'];
if(test){
 const out=path.join(fs.mkdtempSync(path.join(os.tmpdir(),'night-test-')),'CheckChatGptLinks.exe');
 execFileSync(compiler,[...args,'/target:exe','/out:'+out,'CheckChatGptLinks.cs','ChatGptLinks.cs'],options);
 execFileSync(out,[],options);
 process.exit(0);
}
const query="$ErrorActionPreference='Stop'; $p=Get-AppxPackage -Name OpenAI.Codex | Where-Object { $_.PackageFamilyName -eq 'OpenAI.Codex_2p2nqsd0c76g0' -and $_.SignatureKind -eq 'Store' -and $_.Status -eq 'Ok' } | Sort-Object { [version]$_.Version } -Descending | Select-Object -First 1; if(!$p){exit 1}; [Console]::OutputEncoding=[Text.Encoding]::UTF8; [Console]::Write($p.InstallLocation)";
const install=execFileSync(ps,['-NoProfile','-NoLogo','-NonInteractive','-Command',query],{encoding:'utf8',windowsHide:true}).trim();
assert(path.isAbsolute(install),'Store client missing');
const icon=path.join(install,'app','resources','icon-chatgpt.ico');
const bytes=fs.readFileSync(icon);
const images=Array.from({length:bytes.readUInt16LE(4)},(_,i)=>{
 const entry=6+16*i, start=bytes.readUInt32LE(entry+12);
 return bytes.subarray(start,start+bytes.readUInt32LE(entry+8));
});
const name='Codex · 夜航.exe',temp=path.join(__dirname,name),out=path.resolve(__dirname,'..',name);
execFileSync(compiler,[...args,'/target:winexe','/win32icon:'+icon,'/out:'+temp,'NightLauncher.cs','ChatGptLinks.cs'],options);
const compiled=fs.readFileSync(temp);
assert(images.length && images.every(frame=>frame.length && compiled.includes(frame)),'Official icon verification failed');
if(!staging){
 if(fs.existsSync(out))fs.copyFileSync(out,out+'.'+Date.now()+'.bak',fs.constants.COPYFILE_EXCL);
 fs.renameSync(temp,out);
}
console.log('Verified official icon frames:',images.length,'Launcher:',staging?temp:out);
