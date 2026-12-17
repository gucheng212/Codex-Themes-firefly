using System;
using System.IO;
using System.Threading;

internal static class CheckChatGptLinks {
    static void Assert(bool ok,string test){if(!ok)throw new Exception(test);Console.WriteLine("PASS "+test);}
    [STAThread] public static int Main(){
        try {
            string app=ChatGptLinks.Detect();
            Assert(!String.IsNullOrEmpty(app),"resolve registered Store client "+app);
            var dir=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"ChatGPTLinkTest-"+Guid.NewGuid().ToString("N"))).FullName;
            Console.WriteLine("Test directory "+dir);
            var start=Directory.CreateDirectory(Path.Combine(dir,"programs")).FullName;
            var desk=Directory.CreateDirectory(Path.Combine(dir,"desktop")).FullName;
            var pin=Directory.CreateDirectory(Path.Combine(dir,"pin")).FullName;
            var original=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs),"ChatGPT.lnk");
            var test=Path.Combine(start,"ChatGPT.lnk");
            File.Copy(original,test);
            var demo=Path.Combine(desk,"ChatGPT.lnk");
            var third=Path.Combine(pin,"ChatGPT.lnk");
            var launcher=Path.Combine(dir,"Codex · 夜航.exe");
            File.Copy(typeof(CheckChatGptLinks).Assembly.Location,launcher);
            dynamic sh=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
            dynamic link=sh.CreateShortcut(test);
            string missing=@"C:\Program Files\WindowsApps\OpenAI.Codex_1.0.0.0_x64__2p2nqsd0c76g0\app\ChatGPT.exe";
            link.TargetPath=missing;
            link.WorkingDirectory=Path.GetDirectoryName(missing);
            link.IconLocation=missing+",0";
            link.Arguments="--sample-flag";
            link.Save();
            dynamic themed=sh.CreateShortcut(demo);
            themed.TargetPath=launcher;themed.IconLocation=missing+",0";themed.Save();
            dynamic unrelated=sh.CreateShortcut(third);
            unrelated.TargetPath=Path.Combine(Environment.SystemDirectory,"notepad.exe");unrelated.Save();
            DateTime oldOther=File.GetLastWriteTimeUtc(third);
            var night=Path.Combine(start,"Codex · 夜航.lnk");
            File.Copy(demo,night);
            var nightPin=Path.Combine(pin,"Codex · 夜航.lnk");
            File.Copy(demo,nightPin);
            var other=Path.Combine(start,"Codex · 流萤.lnk");
            File.Copy(demo,other);
            var repair=new ChatGptLinks(app,launcher,dir,start,desk,pin);
            repair.Run(true);
            dynamic restored=sh.CreateShortcut(test);
            string stable=Path.Combine(dir,"ChatGPT-Official.ico");
            Console.WriteLine("Resolved: "+restored.TargetPath+" / "+restored.IconLocation);
            Assert(restored.TargetPath==app && restored.WorkingDirectory==Path.GetDirectoryName(app),"stale target and working directory");
            Assert(restored.IconLocation==stable+",0" && File.Exists(stable),"stable official icon");
            Assert(restored.Arguments=="--sample-flag","shortcut arguments");
            dynamic explorer=Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application"));
            string id=explorer.NameSpace(start).ParseName("ChatGPT.lnk").ExtendedProperty("System.AppUserModel.ID");
            Assert(id=="com.openai.codex","app ID preserved");
            Assert(sh.CreateShortcut(demo).TargetPath==launcher && sh.CreateShortcut(demo).IconLocation==stable+",0","desktop theme retained");
            Assert(File.GetLastWriteTimeUtc(third)==oldOther,"unrelated shortcut untouched");
            Assert(sh.CreateShortcut(night).IconLocation==stable+",0" && sh.CreateShortcut(nightPin).IconLocation==stable+",0","night and pinned icons");
            Assert(sh.CreateShortcut(other).IconLocation==missing+",0","other launcher unchanged");
            var alternate=Path.Combine(Directory.CreateDirectory(Path.Combine(dir,"Other")).FullName,"ChatGPT-Official.ico");
            File.Copy(stable,alternate);
            restored.IconLocation=alternate+",0";restored.Save();
            DateTime stamp=File.GetLastWriteTimeUtc(test);
            int count=repair.Changes;
            repair.Run(true);
            Assert(count==repair.Changes && File.GetLastWriteTimeUtc(test)==stamp,"no repeated writes");
            restored.IconLocation=app+",0";restored.Save();repair.Run(false);
            Assert(sh.CreateShortcut(test).IconLocation==stable+",0","post-launch rewrite repaired");
            File.WriteAllText(stable,"damaged");repair.Run(true);
            Assert(new FileInfo(stable).Length==new FileInfo(Path.Combine(Path.GetDirectoryName(app),"resources","icon-chatgpt.ico")).Length,"icon recovery");
            return 0;
        }catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
