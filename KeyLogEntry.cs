using System;

namespace KeyEventLoggerOOP;

public class KeyLogEntry
{
    public DateTime Timestamp { get; }
    public string KeyName { get; }
    public string EventType { get; }
    public string Modifiers { get; }

    public KeyLogEntry(string keyName, string eventType, string modifiers)
    {
        Timestamp = DateTime.Now;
        KeyName = keyName;
        EventType = eventType;
        Modifiers = string.IsNullOrEmpty(modifiers) ? "Yok" : modifiers;
    }

    public string ToLogLine()
    {
        return $"[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] Tus: {KeyName,-15} | Olay: {EventType,-10} | Modifiye: {Modifiers}";
    }

    public string ToCsvLine()
    {
        return $"{Timestamp:yyyy-MM-dd HH:mm:ss.fff},{KeyName},{EventType},{Modifiers}";
    }
}
