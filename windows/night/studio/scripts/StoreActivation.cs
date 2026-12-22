using System;
using System.Runtime.InteropServices;
[ComImport, Guid("2E941141-7F97-4756-BA1D-9DECDE894A3D"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
interface IApplicationActivationManager {
    [PreserveSig] int ActivateApplication([MarshalAs(UnmanagedType.LPWStr)] string id,
        [MarshalAs(UnmanagedType.LPWStr)] string args, uint options, out uint process);
}
public static class StoreActivation {
    public static uint Activate(string id, string args) {
        var cls = Type.GetTypeFromCLSID(new Guid("45BA127D-10A8-46EA-8AB7-56EA9078943C"), true);
        var manager = (IApplicationActivationManager)Activator.CreateInstance(cls);
        uint pid;
        Marshal.ThrowExceptionForHR(manager.ActivateApplication(id,args,0,out pid));
        return pid;
    }
    [STAThread] public static int Main(string[] args) {
        int port;
        if (args.Length != 1) return 2;
        bool sky = args[0] == "skydive";
        if (!int.TryParse(sky ? "0" : args[0], out port) ||
            (port != 0 && (port < 1024 || port > 65535))) return 2;
        var switches = sky ? "--open-skydive" : port == 0 ? "" : "--remote-debugging-address=127.0.0.1 --remote-debugging-port=" + port;
        try {
            Console.WriteLine(Activate("OpenAI.Codex_2p2nqsd0c76g0!App", switches));
            return 0;
        } catch (Exception e) {
            Console.Error.WriteLine("Store activation failed: 0x" + e.HResult.ToString("X8"));
            return 3;
        }
    }
}
