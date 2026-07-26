using System.Diagnostics;
using System.Runtime.InteropServices;

namespace pst.Core;

public static class ClipboardUtility
{
    public static bool CopyToClipboard(string text)
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                if (TryRunProcess("xclip", "-selection clipboard", text)) return true;
                if (TryRunProcess("xsel", "--clipboard --input", text)) return true;
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                if (TryRunProcess("pbcopy", "", text)) return true;
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                if (TryRunProcess("clip", "", text)) return true;
            }
            return false;
        }
        catch
        {
            return false;
        }
    }

    private static bool TryRunProcess(string fileName, string args, string input)
    {
        try
        {
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = args,
                    RedirectStandardInput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            process.Start();
            using (var writer = process.StandardInput)
            {
                writer.Write(input);
            }
            process.WaitForExit(1000);
            return process.ExitCode == 0;
        }
        catch
        {
            return false;
        }
    }
}