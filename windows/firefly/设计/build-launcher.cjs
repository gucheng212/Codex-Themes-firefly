const fs = require('node:fs');
const path = require('node:path');
const {execFileSync} = require('node:child_process');

// Use the official ChatGPT executable icon, including every size.
const app = process.argv[2];
if (!app) throw new Error('请传入已安装的桌面客户端 app 目录。');
const icon = path.resolve(app, 'resources', 'icon-chatgpt.ico');
const bytes = fs.readFileSync(icon);
const images = Array.from({length:bytes.readUInt16LE(4)}, (_, i) => {
  const entry = 6 + 16 * i;
  const start = bytes.readUInt32LE(entry + 12);
  return bytes.subarray(start, start + bytes.readUInt32LE(entry + 8));
});
const out = path.resolve(__dirname, '..', 'Codex · 流萤.exe');
const temp = path.join(__dirname, 'Codex · 流萤.exe');
execFileSync(path.join(process.env.SystemRoot,'Microsoft.NET','Framework64','v4.0.30319','csc.exe'),
  ['/nologo','/target:winexe','/codepage:65001','/optimize+','/win32icon:'+icon,'/out:'+temp,'FireflyLauncher.cs','ChatGptLinks.cs'],{cwd:__dirname,stdio:'inherit'});
const compiled = fs.readFileSync(temp);
if (!images.length || !images.every(frame => frame.length && compiled.includes(frame))) throw new Error('图标校验失败');
if (!process.argv.includes('--stage')) fs.renameSync(temp, out);
console.log('Verified original icon sizes:', images.length);
