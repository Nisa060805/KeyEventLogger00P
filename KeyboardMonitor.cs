using System;
using System.Collections.Generic;
using Raylib_cs;

namespace KeyEventLoggerOOP;

public class KeyboardMonitor
{
    public event Action<KeyLogEntry>? OnKeyLogged;

    private readonly List<KeyLogEntry> _history = new();
    private readonly ILogStorage _storage;
    private readonly KeyboardKey[] _trackedKeys;

    public IReadOnlyList<KeyLogEntry> History => _history.AsReadOnly();
    public int TotalPressCount { get; private set; }

    public KeyboardMonitor(ILogStorage storage)
    {
        _storage = storage;
        _trackedKeys = Enum.GetValues<KeyboardKey>();
    }

    public void PollEvents()
    {
        string modifiers = GetActiveModifiers();

        foreach (var key in _trackedKeys)
        {
            if (key == KeyboardKey.Null) continue;

            if (Raylib.IsKeyPressed(key))
            {
                TotalPressCount++;
                RecordEvent(key.ToString(), "PRESSED", modifiers);
            }
            else if (Raylib.IsKeyReleased(key))
            {
                RecordEvent(key.ToString(), "RELEASED", modifiers);
            }
        }
    }

    private void RecordEvent(string keyName, string eventType, string modifiers)
    {
        var entry = new KeyLogEntry(keyName, eventType, modifiers);
        _history.Add(entry);
        _storage.AppendLog(entry);
        OnKeyLogged?.Invoke(entry);
    }

    private string GetActiveModifiers()
    {
        var list = new List<string>();
        if (Raylib.IsKeyDown(KeyboardKey.LeftShift) || Raylib.IsKeyDown(KeyboardKey.RightShift)) list.Add("Shift");
        if (Raylib.IsKeyDown(KeyboardKey.LeftControl) || Raylib.IsKeyDown(KeyboardKey.RightControl)) list.Add("Ctrl");
        if (Raylib.IsKeyDown(KeyboardKey.LeftAlt) || Raylib.IsKeyDown(KeyboardKey.RightAlt)) list.Add("Alt/Option");
        if (Raylib.IsKeyDown(KeyboardKey.LeftSuper) || Raylib.IsKeyDown(KeyboardKey.RightSuper)) list.Add("Cmd/Super");
        return string.Join("+", list);
    }

    public void ExportCsv(string path = "key_events_export.csv")
    {
        _storage.ExportAll(_history, path);
    }

    public void ClearHistory()
    {
        _history.Clear();
        TotalPressCount = 0;
    }
}
