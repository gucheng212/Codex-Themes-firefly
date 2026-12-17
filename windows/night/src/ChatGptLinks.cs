using System;
using System.IO;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

internal sealed class ChatGptLinks {
    const string Model = "com.openai.codex";
    const string Family = "OpenAI.Codex_2p2nqsd0c76g0";
    const string FolderPattern = @"\\WindowsApps\\OpenAI\.Codex_\d+\.\d+\.\d+\.\d+_(?:x64|x86|arm64|neutral)__2p2nqsd0c76g0\\app\\ChatGPT\.exe$";
    readonly dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
    readonly dynamic explorer = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application"));
    readonly string launcher, icon, backup, programDir, desktopDir, pinnedDir;
    public readonly string Client;
    public int Changes {get; private set;}

    [DllImport("shell32.dll",CharSet=CharSet.Unicode)]
    static extern void SHChangeNotify(int eventId, uint flags, string path, IntPtr unused);
    static bool Equal(string x,string y) { return String.Equals(x,y,StringComparison.OrdinalIgnoreCase); }
    static bool OfficialPath(string path) {
        return !String.IsNullOrEmpty(path) && Regex.IsMatch(path, @"^[a-z]:\\(?:Program Files\\)?WindowsApps\\OpenAI\.Codex_",RegexOptions.IgnoreCase)
            && Regex.IsMatch(path,FolderPattern,RegexOptions.IgnoreCase);
    }
    // Resolve the registered Store package for this user, never the newest folder on disk.
    public static string Detect() {
        const string query = "$ErrorActionPreference='Stop'; $pkg=Get-AppxPackage -Name OpenAI.Codex | Where-Object { $_.PackageFamilyName -eq '"+Family+@"' -and $_.SignatureKind -eq 'Store' -and $_.Status -eq 'Ok' -and $_.InstallLocation } | Sort-Object { [version]$_.Version } -Descending | Select-Object -First 1; if(!$pkg){exit 1}; $exe=Join-Path $pkg.InstallLocation 'app\ChatGPT.exe'; if(!(Test-Path -LiteralPath $exe -PathType Leaf)){exit 1}; [Console]::OutputEncoding=[Text.Encoding]::UTF8; [Console]::Write($exe)";
        var psi = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,@"WindowsPowerShell\v1.0\powershell.exe"),
            "-NoLogo -NoProfile -NonInteractive -Command \""+query+"\"");
        psi.UseShellExecute=false; psi.CreateNoWindow=true; psi.RedirectStandardOutput=true;
        psi.StandardOutputEncoding=Encoding.UTF8;
        using(var p=Process.Start(psi)){
            if(!p.WaitForExit(12000) || p.ExitCode!=0) return null;
            string file=p.StandardOutput.ReadToEnd().Trim();
            return OfficialPath(file) && File.Exists(file) ? file : null;
        }
    }
    public ChatGptLinks(string client,string exe,string data,string programs,string desktop,string pin){
        Client=client; launcher=exe; programDir=programs; desktopDir=desktop; pinnedDir=pin;
        icon=Path.Combine(data,"ChatGPT-Official.ico");
        backup=Path.Combine(data,"快捷方式备份");
    }
    public static ChatGptLinks Current(string client){
        string home=AppDomain.CurrentDomain.BaseDirectory;
        return new ChatGptLinks(client,Path.Combine(home,"Codex · 夜航.exe"),Path.Combine(home,"src"),
            Environment.GetFolderPath(Environment.SpecialFolder.Programs),
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),@"Microsoft\Internet Explorer\Quick Launch\User Pinned\TaskBar"));
    }
    static string Digest(string path){
        using(var hash=SHA256.Create()) using(var stream=File.OpenRead(path))
            return Convert.ToBase64String(hash.ComputeHash(stream));
    }
    static bool Linked(string path){return (File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0;}
    string AppId(string file){
        dynamic folder=explorer.NameSpace(Path.GetDirectoryName(file));
        dynamic item=folder.ParseName(Path.GetFileName(file));
        return Convert.ToString(item.ExtendedProperty("System.AppUserModel.ID")) ?? "";
    }
    void SaveBackup(string file,string label){
        Directory.CreateDirectory(backup);
        string dest=Path.Combine(backup,label+"-"+Path.GetFileName(file)+".bak");
        if(!File.Exists(dest)) File.Copy(file,dest,false);
    }
    bool UpdateIcon(){
        string original=Path.Combine(Path.GetDirectoryName(Client),"resources","icon-chatgpt.ico");
        if(!File.Exists(original)) return false; // Retain the last working icon if the layout changes.
        if(File.Exists(icon) && (Linked(icon)||Digest(icon)==Digest(original)))return false;
        using(var input=new BinaryReader(File.OpenRead(original))){
            if(input.ReadUInt16()!=0||input.ReadUInt16()!=1||input.ReadUInt16()==0)throw new InvalidDataException();
        }
        string tmp=icon+"."+Guid.NewGuid().ToString("N")+".tmp";
        File.Copy(original,tmp,false);
        try {
            if(File.Exists(icon)){SaveBackup(icon,"Original"); File.Replace(tmp,icon,null);}
            else File.Move(tmp,icon);
        } finally {if(File.Exists(tmp)) File.Delete(tmp);}
        Changes++;
        return true;
    }
    void Repair(string file,string label,bool refresh) {
        if(!File.Exists(file)||Linked(file))return;
        dynamic current=shell.CreateShortcut(file);
        string old=current.TargetPath;
        bool themed=Equal(old,launcher);
        if(!themed && !OfficialPath(old))return;
        string id=AppId(file);
        if(!themed && !Equal(id,Model) && !(label=="Taskbar" && String.IsNullOrEmpty(id)))return;
        string desired=themed?launcher:Client;
        string expectedFolder=Path.GetDirectoryName(desired);
        string wantedIcon=icon+",0";
        // A second theme may already maintain an identical official icon.
        // Keep that stable reference for the original ChatGPT shortcut only.
        string existing=current.IconLocation;
        if(!themed && !String.IsNullOrEmpty(existing) && !Equal(existing,wantedIcon) &&
           existing.EndsWith(",0",StringComparison.Ordinal)) {
            string other=existing.Substring(0,existing.Length-2);
            if(Regex.IsMatch(other,@"^[A-Za-z]:\\") && Equal(Path.GetFileName(other),"ChatGPT-Official.ico") &&
               File.Exists(other) && !Linked(other) && new FileInfo(other).Length==new FileInfo(icon).Length &&
               Digest(other)==Digest(icon)) wantedIcon=existing;
        }
        bool change=!Equal(old,desired)||!Equal(current.IconLocation,wantedIcon)||!Equal(current.WorkingDirectory,expectedFolder);
        if(change){
            string stamp=Digest(file);
            string tmp=Path.Combine(Path.GetDirectoryName(icon),Guid.NewGuid().ToString("N")+".lnk");
            File.Copy(file,tmp,false);
            try{
                dynamic copy=shell.CreateShortcut(tmp);
                if(!Equal(old,desired))copy.TargetPath=desired;
                copy.WorkingDirectory=expectedFolder;
                copy.IconLocation=wantedIcon;
                copy.Save();
                dynamic verify=shell.CreateShortcut(tmp);
                if(!Equal(verify.TargetPath,desired)||!Equal(verify.WorkingDirectory,expectedFolder)||
                    !Equal(verify.IconLocation,wantedIcon)||verify.Arguments!=current.Arguments||!Equal(AppId(tmp),id))
                    throw new InvalidDataException("Shortcut validation failed: "+label);
                if(stamp!=Digest(file))throw new IOException("Link changed during update");
                SaveBackup(file,label);
                // Stage next to the shortcut so replacement works across volumes.
                string stage=file+"."+Guid.NewGuid().ToString("N")+".tmp";
                File.Copy(tmp,stage,false);
                try{File.Replace(stage,file,null);}
                finally{if(File.Exists(stage))File.Delete(stage);}
                Changes++;
            } finally{if(File.Exists(tmp))File.Delete(tmp);}
        }
        if(refresh||change)SHChangeNotify(0x2000,0x2005,file,IntPtr.Zero);
    }
    public void Run(bool syncIcon) {
        if(!OfficialPath(Client)||!File.Exists(Client))throw new FileNotFoundException("Client unavailable");
        int start=Changes;
        Directory.CreateDirectory(Path.GetDirectoryName(icon));
        bool refresh=syncIcon && UpdateIcon();
        if(!File.Exists(icon)||Linked(icon))throw new FileNotFoundException("Icon unavailable");
        Exception error=null;
        foreach(var pair in new[]{new[]{programDir,"Start"},new[]{desktopDir,"Desktop"},new[]{pinnedDir,"Taskbar"}}){
            if(!Directory.Exists(pair[0]))continue;
            foreach(string name in new[]{"ChatGPT.lnk","Codex · 夜航.lnk"}){
                try { Repair(Path.Combine(pair[0],name),pair[1],refresh); }
                catch(Exception e){error=e;}
            }
        }
        if(Changes!=start) SHChangeNotify(0x08000000,0x2000,null,IntPtr.Zero);
        if(error!=null)throw error;
    }
}
