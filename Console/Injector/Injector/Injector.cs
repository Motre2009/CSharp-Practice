using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Injector; 

class Injector
{
    [DllImport("kernel32.dll")]
    public static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

    [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
    public static extern IntPtr GetModuleHandle(string lpModuleName);

    [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
    public static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

    [DllImport("kernel32.dll")]
    public static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttributes,
        uint dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, IntPtr lpThreadId);

    [DllImport("kernel32.dll", SetLastError = true, ExactSpelling = true)]
    static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress,
        uint dwSize, uint flAllocationType, uint flProtect);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress,
        byte[] lpBuffer, uint nSize, out IntPtr lpNumberOfBytesWritten);

    const int PROCESS_CREATE_THREAD = 0x0002;
    const int PROCESS_QUERY_INFORMATION = 0x0400;
    const int PROCESS_VM_OPERATION = 0x0008;
    const int PROCESS_VM_WRITE = 0x0020;
    const int PROCESS_VM_READ = 0x0010;

    static void Main(string[] args)
    {
        Console.WriteLine("Шукаємо процес VipApp...");
        Process[] processes = Process.GetProcessesByName("VipApp");
        if (processes.Length == 0)
        {
            Console.WriteLine("❌ Процес не знайдено. Запустіть VipApp.exe!");
            return;
        }

        Process target = processes[0];
        Console.WriteLine($"Знайдено PID: {target.Id}");

        IntPtr hProcess = OpenProcess(
            PROCESS_CREATE_THREAD | PROCESS_QUERY_INFORMATION | PROCESS_VM_OPERATION | PROCESS_VM_WRITE | PROCESS_VM_READ,
            false, target.Id);

        if (hProcess == IntPtr.Zero)
        {
            Console.WriteLine("❌ Не вдалося відкрити процес.");
            return;
        }

        string dllPath = System.IO.Path.GetFullPath("VipBypass.dll");
        Console.WriteLine($"Ін'єктуємо: {dllPath}");

        // Виділяємо пам’ять у цільовому процесі
        IntPtr allocMem = VirtualAllocEx(hProcess, IntPtr.Zero, (uint)dllPath.Length + 1,
            0x1000 /* MEM_COMMIT */, 0x40 /* PAGE_EXECUTE_READWRITE */);

        if (allocMem == IntPtr.Zero)
        {
            Console.WriteLine("❌ Не вдалося виділити пам’ять.");
            return;
        }

        // Записуємо шлях до DLL
        byte[] dllBytes = System.Text.Encoding.Default.GetBytes(dllPath);
        WriteProcessMemory(hProcess, allocMem, dllBytes, (uint)dllBytes.Length, out _);

        // Отримуємо адресу LoadLibraryA
        IntPtr loadLibraryAddr = GetProcAddress(GetModuleHandle("kernel32.dll"), "LoadLibraryA");

        // Створюємо новий потік, який завантажить DLL
        IntPtr remoteThread = CreateRemoteThread(hProcess, IntPtr.Zero, 0, loadLibraryAddr, allocMem, 0, IntPtr.Zero);

        if (remoteThread != IntPtr.Zero)
        {
            Console.WriteLine("✅ DLL ін'єктована! Перевірте VipApp.");
            System.Threading.Thread.Sleep(1000);
        }
        else
        {
            Console.WriteLine("❌ Помилка ін'єкції.");
        }
    }
}
