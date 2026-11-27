using System;
using System.Linq;
using Raylib_cs;

namespace KeyEventLoggerOOP;

class Program
{
    static void Main()
    {
        const int screenWidth = 900;
        const int screenHeight = 620;

        Raylib.InitWindow(screenWidth, screenHeight, "Key Event Logger - OOP Odevi");
        Raylib.SetExitKey(KeyboardKey.Null);
        Raylib.SetTargetFPS(60);

        ILogStorage storage = new FileLogStorage("key_events.log");
        KeyboardMonitor monitor = new(storage);

        string statusMessage = "Dinleme aktif... Klavyeden herhangi bir tusa basin.";
        string lastKeyDisplay = "-";

        monitor.OnKeyLogged += (entry) =>
        {
            if (entry.EventType == "PRESSED")
            {
                lastKeyDisplay = $"{entry.KeyName} ({entry.Modifiers})";
            }
        };

        while (!Raylib.WindowShouldClose())
        {
            monitor.PollEvents();

            if (Raylib.IsKeyPressed(KeyboardKey.F1))
            {
                monitor.ExportCsv("key_events_export.csv");
                statusMessage = "Tum kayitlar 'key_events_export.csv' dosyasina aktarildi!";
            }
            else if (Raylib.IsKeyPressed(KeyboardKey.F2))
            {
                monitor.ClearHistory();
                lastKeyDisplay = "-";
                statusMessage = "Ekran gecmisi temizlendi.";
            }

            Raylib.BeginDrawing();
            Raylib.ClearBackground(new Color(24, 26, 32, 255));

            Raylib.DrawRectangle(20, 20, screenWidth - 40, 110, new Color(36, 40, 50, 255));
            Raylib.DrawText("KEY EVENT LOGGER (OOP)", 40, 35, 24, Color.SkyBlue);
            Raylib.DrawText($"Son Basilan Tus: {lastKeyDisplay}", 40, 72, 18, Color.Gold);
            Raylib.DrawText($"Toplam Basim: {monitor.TotalPressCount}", 580, 72, 18, Color.Lime);
            Raylib.DrawText("[F1] CSV Disa Aktar   |   [F2] Gecmisi Temizle", 40, 102, 15, Color.LightGray);

            Raylib.DrawRectangle(20, 145, screenWidth - 40, 415, new Color(18, 20, 25, 255));
            Raylib.DrawText("Canli Olay Akisi (Son 16 Kayit):", 35, 158, 17, Color.RayWhite);

            var recentLogs = monitor.History.TakeLast(16).Reverse().ToList();
            int yPos = 190;
            foreach (var log in recentLogs)
            {
                Color rowColor = log.EventType == "PRESSED" ? Color.Green : Color.Orange;
                Raylib.DrawText(log.ToLogLine(), 35, yPos, 15, rowColor);
                yPos += 22;
            }

            Raylib.DrawText(statusMessage, 25, 578, 16, Color.SkyBlue);

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}
