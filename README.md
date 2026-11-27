# Key Event Logger (C# / .NET)

Nesne Tabanlı Programlama (OOP) dersi kapsamında C# ve .NET kullanılarak geliştirilmiş gerçek zamanlı klavye olay izleyici (Key Event Logger) uygulamasıdır.

## Kullanılan Teknolojiler ve OOP Mimarisi
- Dil & Platform: C# / .NET
- Grafik Arayüzü: Raylib-cs
- KeyLogEntry Sınıfı: Yakalanan her tuş olayının zaman damgasını, tuş adını, olay türünü (PRESSED/RELEASED) ve modifiye tuşlarını kapsüller.
- ILogStorage Arayüzü & FileLogStorage Sınıfı: Bağımlılığın tersine çevrilmesi prensibiyle logların anlık .log dosyasına yazılmasını ve .csv formatında dışa aktarılmasını yönetir.
- KeyboardMonitor Sınıfı: Klavye durumlarını dinler ve C# event/Action delegeleri üzerinden arayüze canlı bildirim gönderir.

## Çalıştırma Adımları
1. Projeyi klonlayın: git clone https://github.com/Nisa060805/KeyEventLoggerOOP.git
2. Proje klasörüne girin: cd KeyEventLoggerOOP
3. Uygulamayı çalıştırın: dotnet run
4. Kontroller: Klavyedeki herhangi bir tuşa basarak olayları izleyebilir, F1 ile CSV çıktısı alabilir, F2 ile ekran geçmişini temizleyebilirsiniz.

## Ekran Görüntüleri
![Canlı Tuş Kayıtları](screenshot1.png)
![CSV Dışa Aktarma](screenshot2.png)
