using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

// Runs the real console application through Windows ConPTY; no shell is started.
public sealed class TaskTrackerConsoleSession : IDisposable
{
    [StructLayout(LayoutKind.Sequential)] struct Coord { public short X, Y; }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    struct StartupInfo {
        public int cb; public string reserved, desktop, title;
        public int x, y, xSize, ySize, xChars, yChars, fill, flags;
        public short showWindow, reservedSize;
        public IntPtr reservedPointer, stdin, stdout, stderr;
    }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct StartupInfoEx { public StartupInfo info; public IntPtr attributes; }
    [StructLayout(LayoutKind.Sequential)] struct ProcessInfo { public IntPtr process, thread; public int pid, tid; }
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool CreatePipe(out IntPtr read, out IntPtr write, IntPtr attributes, uint size);
    [DllImport("kernel32.dll")] static extern int CreatePseudoConsole(Coord size, IntPtr input, IntPtr output, uint flags, out IntPtr console);
    [DllImport("kernel32.dll")] static extern void ClosePseudoConsole(IntPtr console);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool InitializeProcThreadAttributeList(IntPtr list, int count, int flags, ref IntPtr size);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool UpdateProcThreadAttribute(IntPtr list, uint flags, IntPtr attribute, IntPtr value, IntPtr size, IntPtr oldValue, IntPtr returnSize);
    [DllImport("kernel32.dll")] static extern void DeleteProcThreadAttributeList(IntPtr list);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] static extern bool CreateProcessW(string app, StringBuilder command, IntPtr processAttributes, IntPtr threadAttributes, bool inherit, uint flags, IntPtr environment, string cwd, ref StartupInfoEx startup, out ProcessInfo process);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool ReadFile(IntPtr file, byte[] buffer, uint count, out uint read, IntPtr overlapped);
    [DllImport("kernel32.dll", SetLastError = true)] static extern bool WriteFile(IntPtr file, byte[] buffer, uint count, out uint written, IntPtr overlapped);
    [DllImport("kernel32.dll")] static extern uint WaitForSingleObject(IntPtr handle, uint milliseconds);
    [DllImport("kernel32.dll")] static extern bool GetExitCodeProcess(IntPtr process, out uint code);
    [DllImport("kernel32.dll")] static extern bool TerminateProcess(IntPtr process, uint code);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr handle);
    readonly StringBuilder transcript = new StringBuilder();
    readonly object sync = new object();
    IntPtr console, input, output, process;
    Task reader;
    public int ProcessId { get; private set; }
    public string Transcript { get { lock (sync) return transcript.ToString(); } }
    public bool Exited { get { return WaitForSingleObject(process, 0) == 0; } }
    public uint ExitCode { get { uint code; GetExitCodeProcess(process, out code); return code; } }

    public TaskTrackerConsoleSession(string executable, string cwd)
    {
        IntPtr inputRead, outputWrite;
        if (!CreatePipe(out inputRead, out input, IntPtr.Zero, 0) || !CreatePipe(out output, out outputWrite, IntPtr.Zero, 0)) throw new Win32Exception();
        Marshal.ThrowExceptionForHR(CreatePseudoConsole(new Coord { X = 150, Y = 45 }, inputRead, outputWrite, 0, out console));
        reader = Task.Run(() => {
            var bytes = new byte[8192]; var chars = new char[8192]; var decoder = Encoding.UTF8.GetDecoder(); uint count;
            while (ReadFile(output, bytes, (uint)bytes.Length, out count, IntPtr.Zero) && count > 0) {
                int n = decoder.GetChars(bytes, 0, (int)count, chars, 0);
                lock (sync) transcript.Append(chars, 0, n);
            }
        });
        var size = IntPtr.Zero;
        InitializeProcThreadAttributeList(IntPtr.Zero, 1, 0, ref size);
        var list = Marshal.AllocHGlobal(size);
        try {
            if (!InitializeProcThreadAttributeList(list, 1, 0, ref size)) throw new Win32Exception();
            if (!UpdateProcThreadAttribute(list, 0, new IntPtr(0x00020016), console, new IntPtr(IntPtr.Size), IntPtr.Zero, IntPtr.Zero)) throw new Win32Exception();
            var startup = new StartupInfoEx { attributes = list };
            startup.info.cb = Marshal.SizeOf(typeof(StartupInfoEx));
            ProcessInfo info;
            if (!CreateProcessW(executable, new StringBuilder("\"" + executable + "\""), IntPtr.Zero, IntPtr.Zero, false, 0x00080000, IntPtr.Zero, cwd, ref startup, out info)) throw new Win32Exception();
            process = info.process; ProcessId = info.pid; CloseHandle(info.thread);
        } finally {
            DeleteProcThreadAttributeList(list); Marshal.FreeHGlobal(list);
            CloseHandle(inputRead); CloseHandle(outputWrite);
        }
    }
    public void SendLine(string value) {
        var bytes = Encoding.UTF8.GetBytes((value ?? "") + "\r"); uint written;
        if (!WriteFile(input, bytes, (uint)bytes.Length, out written, IntPtr.Zero) || written != bytes.Length) throw new Win32Exception();
    }
    public int WaitFor(string text, int start = 0, int timeoutMs = 10000) {
        var timer = Stopwatch.StartNew();
        while (timer.ElapsedMilliseconds < timeoutMs) {
            string all = Transcript; int found = all.IndexOf(text, Math.Min(start, all.Length), StringComparison.Ordinal);
            if (found >= 0) return found + text.Length;
            if (Exited) throw new InvalidOperationException("Application exited before prompt: " + text + "\n" + all);
            Thread.Sleep(20);
        }
        throw new TimeoutException("Prompt timeout: " + text + "\n" + Transcript);
    }
    public void WaitExit(int timeoutMs = 10000) {
        if (WaitForSingleObject(process, (uint)timeoutMs) != 0) throw new TimeoutException("Application did not exit");
        Thread.Sleep(150);
    }
    public void Dispose() {
        if (process != IntPtr.Zero && !Exited) { TerminateProcess(process, 99); WaitForSingleObject(process, 2000); }
        if (console != IntPtr.Zero) { ClosePseudoConsole(console); console = IntPtr.Zero; }
        if (reader != null) reader.Wait(2000);
        CloseHandle(input); CloseHandle(output); CloseHandle(process);
    }
}
