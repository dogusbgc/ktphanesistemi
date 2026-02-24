# Akıllı Kütüphane Sistemi (Smart Library System)

Bu proje, Nesne Yönelimli Programlama (OOP) prensipleri ve ileri seviye tasarım desenleri (Design Patterns) kullanılarak C# ile geliştirilmiş, zengin özelliklere sahip bir konsol tabanlı kütüphane otomasyon sistemidir.

## Özellikler

- **Gelişmiş Öneri Motoru:** Kullanıcının yaşına ve seçtiği kategorilere göre en uygun kitapları filtreleyip popülerliğine göre sıralayan akıllı algoritma.
- **Kapsamlı Eser Yönetimi:** Kitap, dergi ve tez gibi farklı türlerde kaynakların yaş sınırı, kategori ve popülerlik puanı gibi özelliklerle yönetilmesi.
- **Ödünç Alma & İade Sistemi:** Eserlerin anlık durumlarının takibi ve kullanıcıya atanması.
- **Dinamik Ceza Sistemi:** İade süresi geciken (7 günü aşan) kullanıcılar için otomatik ceza süresi hesaplama ve sisteme erişim kısıtlaması.
- **ISBN ile Hızlı Arama:** Kütüphane arşivi içinde özel Indexer yapısı kullanılarak anında eser sorgulama.
- **Veri Kalıcılığı (Data Persistence):** Ödünç alınan eserlerin durumlarını `.txt` dosyasına, tüm kullanıcı işlemlerini (Alma, İade, Ceza, Öneri) ise bir `.csv` log dosyasına kaydetme.

##  Mimari ve Teknolojiler

Proje, sürdürülebilir ve genişletilebilir bir kod yapısı sağlamak amacıyla aşağıdaki yazılım mimarisi konseptlerini kullanmaktadır:

- **Dil:** C# (.NET Core)
- **Tasarım Desenleri (Design Patterns):**
  - **Decorator Pattern:** Temel kütüphane kaynaklarına (TemelKaynak) çalışma zamanında dinamik olarak özellik (Kategori, Yaş Sınırı, Popülerlik) eklemek için kullanıldı.
  - **Chain of Responsibility Pattern:** Kitap öneri sisteminde (Kategori -> Yaş -> Popülerlik) filtreleme adımlarının zincirleme bir şekilde birbirine aktarılması sağlandı.
- **İleri Seviye C# Özellikleri:**
  - **Indexer (`this[int index]` & `this[string isbn]`):** Arşiv sınıfı içinde hem indeks hem de ISBN numarası üzerinden elemanlara doğrudan erişim.
  - **LINQ:** Veri koleksiyonları üzerinde gelişmiş filtreleme ve sıralama işlemleri.
  - **File I/O:** Durum takibi ve loglama işlemleri için dosya okuma/yazma operasyonları.

## Kurulum ve Kullanım

1. Projeyi bilgisayarınıza klonlayın.
2. Visual Studio veya herhangi bir C# derleyicisi (örn. VS Code) ile projeyi açın.
3. Uygulamayı çalıştırın (`F5` veya `dotnet run`).
4. Terminal ekranında kullanıcı adınızı ve yaşınızı girerek sistemi kullanmaya başlayın.

> **Not:** Sistem, ilk çalıştırıldığında içinde önceden tanımlanmış (Mock Data) 30 adet eserle birlikte gelir. Yapılan değişiklikler otomatik olarak uygulamanın çalıştığı dizine kaydedilir.

## Gelecek Geliştirmeler(To-Do)
-  Kullanıcılar için şifreli giriş sistemi.
-  Windows Forms / WPF ile grafiksel kullanıcı arayüzü (GUI) entegrasyonu.
-  SQL veritabanı (MS SQL Server vb.) entegrasyonu.
