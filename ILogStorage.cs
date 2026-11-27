using System.Collections.Generic;

namespace KeyEventLoggerOOP;

public interface ILogStorage
{
    void AppendLog(KeyLogEntry entry);
    void ExportAll(IEnumerable<KeyLogEntry> entries, string filePath);
}
