// ChatGPT's Skydive integration needs the Store identity on the main process.
import {spawn, spawnSync} from 'node:child_process';
import {lstatSync} from 'node:fs';
import path from 'node:path';

const family = 'OpenAI.Codex_2p2nqsd0c76g0';
export function packageName(exe) {
  return /\\WindowsApps\\(OpenAI\.Codex_\d+\.\d+\.\d+\.\d+_(?:x64|x86|arm64|neutral)__2p2nqsd0c76g0)\\app\\ChatGPT\.exe$/i.exec(path.win32.normalize(exe))?.[1];
}

export function registeredEntry(exe) {
  if (!packageName(exe)) throw new Error('Expected the registered ChatGPT Store client');
  // Use the package-specific alias even if the global alias is disabled or shadowed.
  const alias = path.join(process.env.LOCALAPPDATA, 'Microsoft', 'WindowsApps', family, 'chatgpt-desktop.exe');
  // An AppExecLink is a reparse point. existsSync / stat follow it and can falsely report ENOENT.
  lstatSync(alias);
  return alias;
}

export async function activateClient(exe, args, stdio = 'ignore') {
  const child = spawn(registeredEntry(exe), args, {detached:true, stdio});
  await new Promise((ok, fail) => { child.once('spawn', ok); child.once('error', fail); });
  child.unref();
  return child.pid;
}

// Verify the actual process, not the icon, install path or command line.
export function hasPackage(exe, pid) {
  const expected = packageName(exe);
  if (!expected || !Number.isSafeInteger(pid) || pid < 1) return false;
  const script = `$ErrorActionPreference='Stop'
Add-Type -TypeDefinition @'
using System;
using System.Runtime.InteropServices;
using System.Text;
public static class PackageIdentity {
  [DllImport("kernel32.dll", CharSet=CharSet.Unicode)]
  public static extern int GetPackageFullName(IntPtr handle,ref int size,StringBuilder name);
}
'@
$p=Get-Process -Id ${pid}
$n=512
$s=New-Object System.Text.StringBuilder $n
$status=[PackageIdentity]::GetPackageFullName($p.Handle,[ref]$n,$s)
if($status -eq 15700){exit 2}
if($status -ne 0){exit 3}
[Console]::Write($s.ToString())`;
  const ps = path.join(process.env.SystemRoot, 'System32','WindowsPowerShell','v1.0','powershell.exe');
  const result = spawnSync(ps, ['-NoLogo','-NoProfile','-NonInteractive','-Command',script],
    {windowsHide:true,encoding:'utf8',timeout:10000});
  if (result.status === 2) return false;
  if (result.status !== 0) throw new Error('Could not verify ChatGPT package identity');
  return result.stdout.trim().toLowerCase() === expected.toLowerCase();
}
