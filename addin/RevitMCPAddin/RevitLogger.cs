// Auteur : Morel Zeulieu
using System;
using System.IO;

namespace RevitMCPAddin
{
    public static class RevitLogger
    {
        private static readonly string LogPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "RevitMCPAddin", "revit-mcp.log");

        static RevitLogger()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LogPath));
        }

        public static void Log(string message)
        {
            try
            {
                File.AppendAllText(LogPath,
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
            }
            catch { }
        }
    }
}
