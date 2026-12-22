using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using System.Reflection;
[assembly: AssemblyTitle("Codex · 流萤")]
[assembly: AssemblyDescription("在默认 Codex 窗口启用流萤 · 末光")]
[assembly: AssemblyProduct("流萤 · 末光")]
[assembly: AssemblyVersion("1.2.1.0")]
internal static class FireflyLauncher {
    static void LogRepairError(Exception e) {
        try {
            File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"设计","快捷方式修复.log"),
                DateTime.Now.ToString("s")+" "+e.GetType().Name+" "+e.Message);
        } catch { }
    }
    [STAThread] static int Main(string[] args) {
        bool check = args.Length == 1 && args[0] == "--check";
        bool repairOnly = args.Length == 1 && args[0] == "--repair-only";
        bool first;
        using (var guard = new Mutex(true, @"Local\TalosNightDefaultLauncher", out first)) {
            if (!first) return check || repairOnly ? 24 : 0;
            int result;
            ChatGptLinks links = null;
            try {
                string client = ChatGptLinks.Detect();
                if (client == null) throw new FileNotFoundException("未检测到已注册的 ChatGPT 商店客户端");
                links = ChatGptLinks.Current(client);
                if (!check) links.Run(true);
                if (repairOnly) return 0;
            } catch (Exception e) {
                if (!check) LogRepairError(e);
                if (repairOnly || check) return 25;
            }
            try {
                string studio = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "塔卫二 · 晨昏线 Studio"));
                string node = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "nodejs", "node.exe");
                string script = Path.Combine(studio, "studio", "scripts", "launch-night.mjs");
                if (!File.Exists(script) || !File.Exists(node) || !File.Exists(Path.Combine(Path.GetDirectoryName(script),"windows-package.mjs"))) throw new FileNotFoundException();
                if (!File.Exists(Path.Combine(Path.GetDirectoryName(script), "StoreActivation.exe"))) throw new FileNotFoundException();
                var start = new ProcessStartInfo(node, "\"" + script + "\" --firefly" + (check ? " --check" : ""));
                start.WorkingDirectory = studio;
                start.UseShellExecute = false;
                start.CreateNoWindow = true;
                if (links != null) start.EnvironmentVariables["CODEX_THEME_STUDIO_APP_PATH"] = links.Client;
                using (var p = Process.Start(start)) {
                    p.WaitForExit();
                    result = p.ExitCode;
                }
            } catch { result = 23; }
            // The client may regenerate its Start menu shortcut while starting.
            if (!check && links != null) {
                try { links.Run(false); } catch (Exception e) { LogRepairError(e); }
            }
            if (result == 0 || check) return result;
            string message;
            if (result == 26) message = "当前 ChatGPT 缺少 Windows 程序包身份，Skydive 无法打开。请先保存工作，从任务栏右下角托盘完全退出 ChatGPT，再双击桌面「ChatGPT」。";
            else if (result == 27) message = "无法验证 ChatGPT 商店入口或进程身份。请检查 Microsoft Store 版 ChatGPT 已安装并完成更新，再重试。";
            else if (result == 20) message = "检测到普通版或独立版仍在运行。请先保存工作，从系统托盘完全退出 ChatGPT / Codex，再打开「Codex · 流萤」。";
            else if (result == 21) message = "主题管理器需要的本机端口正在使用。请退出旧的主题管理器后再试。";
            else if (result == 22) message = "未能启用「流萤 · 末光」。请检查主题管理器状态，或查看流萤目录下的使用说明。";
            else message = "请检查 Node.js 和主题目录，并将 1.2.1 的三个共用脚本和 StoreActivation.exe 一起放入管理器的 studio/scripts。";
            MessageBox.Show(message,"Codex · 流萤",MessageBoxButtons.OK,MessageBoxIcon.Information);
            return result;
        }
    }
}
