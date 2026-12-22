using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using System.Reflection;
[assembly: AssemblyTitle("Codex · 夜航")]
[assembly: AssemblyDescription("本地夜航主题启动器，使用 Codex 默认配置")]
[assembly: AssemblyProduct("塔卫二 · 晨昏线 Studio")]
[assembly: AssemblyVersion("1.2.1.0")]
internal static class NightLauncher {
  static void LogError(Exception e) {
    try {
      File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"src","夜航快捷方式修复.log"),
        DateTime.Now.ToString("s")+" "+e.GetType().Name+" "+e.Message);
    } catch { }
  }
  [STAThread] static int Main(string[] args) {
    const string title = "Codex · 夜航";
    bool check = args.Length == 1 && args[0] == "--check";
    bool repairOnly = args.Length == 1 && args[0] == "--repair-only";
    bool first;
    using(var guard = new Mutex(true, @"Local\TalosNightDefaultLauncher",out first)) {
      if(!first) return check || repairOnly ? 24 : 0;
      int result;
      ChatGptLinks links=null;
      try {
        string client=ChatGptLinks.Detect();
        if(client==null)throw new FileNotFoundException("未检测到已注册的 ChatGPT 商店客户端");
        links=ChatGptLinks.Current(client);
        if(!check)links.Run(true);
        if(repairOnly)return 0;
      } catch(Exception e) {
        if(!check)LogError(e);
        if(check || repairOnly)return 25;
      }
      try {
        string home=AppDomain.CurrentDomain.BaseDirectory;
        string node=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"nodejs","node.exe");
        string script=Path.Combine(home,"studio","scripts","launch-night.mjs");
        if(!File.Exists(script)||!File.Exists(node)||!File.Exists(Path.Combine(Path.GetDirectoryName(script),"windows-package.mjs")))throw new FileNotFoundException();
        if (!File.Exists(Path.Combine(Path.GetDirectoryName(script), "StoreActivation.exe"))) throw new FileNotFoundException();
        var start=new ProcessStartInfo(node,"\""+script+"\""+(check?" --check":""));
        start.WorkingDirectory=home;
        start.UseShellExecute=false;
        start.CreateNoWindow=true;
        if(links!=null)start.EnvironmentVariables["CODEX_THEME_STUDIO_APP_PATH"]=links.Client;
        using(var p=Process.Start(start)){p.WaitForExit();result=p.ExitCode;}
      } catch { result=23; }
      if(!check && links!=null){
        try { links.Run(false); } catch(Exception e) { LogError(e); }
      }
      if(result==0 || check) return result;
      string message;
      if(result==26)message="当前 ChatGPT 缺少 Windows 程序包身份，Skydive 无法打开。请先保存工作，从任务栏右下角托盘完全退出 ChatGPT，再打开「Codex · 夜航」。";
      else if(result==27)message="无法验证 ChatGPT 商店入口或进程身份。请检查 Microsoft Store 版 ChatGPT 已安装并完成更新，再重试。";
      else if(result==20)message="检测到普通版或独立版仍在后台运行。请保存工作，从系统托盘完全退出所有 ChatGPT / Codex 实例，然后再点「Codex · 夜航」。只关闭窗口可能会保留后台进程。";
      else if(result==21)message="夜航需要的本机端口已被占用。本次没有打开其他窗口。请退出旧主题管理器后再试。";
      else if(result==22)message="夜航管理器启动失败。请检查客户端是否已完全退出，并查看主题目录中的 README.md。";
      else message="请检查 Node.js 和主题目录，并将 1.2.1 的三个共用脚本和 StoreActivation.exe 一起放入管理器的 studio/scripts。";
      MessageBox.Show(message,title,MessageBoxButtons.OK,MessageBoxIcon.Information);
      return result;
    }
  }
}
