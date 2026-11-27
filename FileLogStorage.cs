using System.Collections.Generic;
using System.IO;
using System.Text;

namespace KeyEventLoggerOOP;

public class FileLogStorage : ILogStorage
{
    private readonly string _liveLogPath;

    public FileLogStorage(string liveLogPath = "key_events.log")
    {
        _liveLogPath = liveLogPath;
        if (!File.Exists(_liveLogPath))
        {
            File.WriteAllText(_liveLogPath, "=== KEY EVENT LOGGER KAYIT DOSYASI ===\n", Encoding.UTF8);
        }
    }

    public void AppendLog(KeyLogEntry entry)
    {
        File.AppendAllText(_liveLogPath, entry.ToLogLine() + "\n", Encoding.UTF8);
    }

    public void ExportAll(IEnumerable<KeyLogEntry> entries, string filePath)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ZamanDamgasi,Tus,OlayTuru,ModifiyeTus");
        foreach (var entry in entries)
        {
            sb.AppendLine(entry.ToCsvLine());
        }
        File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
    }
}
