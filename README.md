# Görev ve Proje Takip Uygulaması

C# Nesne Yönelimli Programlama dönem ödevi kapsamında geliştirilen konsol uygulamasıdır. Seçilen konu **Görev ve Proje Takip Uygulaması** olarak belirlenmiştir.

Uygulama, bir yazılım ekibinin tek bir projedeki iş kalemlerini yönetmesini, çalışanlara iş atamasını, işleri tamamlamasını ve geciken işleri raporlamasını sağlar.

## Geliştirici Bilgileri

- **Ad Soyad:** Osman ARIK
- **Öğrenci Numarası:** 251109003
- **GitHub:** https://github.com/osman-ARIK
- **Çalışma Şekli:** Bireysel proje, tüm modüller Osman ARIK tarafından geliştirilmektedir.

## Gereksinimler

- .NET 8 veya üzeri SDK

## Çalıştırma Adımları

Konsol uygulaması:

```bash
dotnet build
dotnet run
```

WinForms grafik arayüzü:

```bash
dotnet run --project GorevTakipUI
```

Uygulama verileri çalışma dizinindeki `veriler.json` dosyasında saklanır ve açılışta otomatik yüklenir.

## Proje Yapısı

```text
GorevTakipUygulamasi/
├── Modeller/
├── Arayuzler/
├── Hatalar/
├── Servisler/
├── Program.cs
├── README.md
└── .gitignore
```

## Sınıflar

- `IAranabilir`: Metin bazlı arama için kullanılan arayüz.
- `IsDurumu`: İş kalemlerinin durumlarını tutan enum yapısı.
- `GecersizIslemException`: İş kuralları ihlal edildiğinde fırlatılan özel hata sınıfı.
- `Calisan`: Çalışan bilgilerini ve kendisine atanan işleri tutan sınıf.
- `IsKalemi`: Tüm iş kalemi türleri için ortak özellikleri barındıran soyut temel sınıf.
- `Gorev`: Öncelik seviyesine göre teslim süresi hesaplanan iş kalemi alt sınıfı.
- `HataKaydi`: Kritik olup olmamasına göre teslim süresi belirlenen hata kaydı alt sınıfı.
- `Arastirma`: Belirli bir konu üzerine yapılan ve sabit teslim süresi olan araştırma alt sınıfı.
- `Proje`: Çalışan ve iş kalemi ekleme, arama, atama, tamamlama ve geciken iş raporlama işlemlerini yöneten sınıf.
- `VeriDeposu`: Proje verilerini JSON dosyasına kaydeden ve açılışta yükleyen yardımcı sınıf.

## Menü İşlemleri

- Çalışan ekleme
- İş kalemi ekleme
- Çalışanları ve iş kalemlerini listeleme
- Ad, unvan, başlık ve açıklamaya göre arama
- İş atama ve tamamlama
- Geciken işler raporu
