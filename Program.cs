using GorevTakipUygulamasi.Arayuzler;
using GorevTakipUygulamasi.Hatalar;
using GorevTakipUygulamasi.Modeller;
using GorevTakipUygulamasi.Servisler;

namespace GorevTakipUygulamasi;

internal class Program
{
    private const string VeriDosyasi = "veriler.json";

    private static void Main(string[] args)
    {
        Proje proje = ProjeYukleVeyaOlustur();

        bool devamEt = true;
        while (devamEt)
        {
            MenuyuGoster(proje.Ad);
            string secim = (Console.ReadLine() ?? string.Empty).Trim();
            Console.WriteLine();

            try
            {
                if (secim == "1")
                {
                    CalisanEkle(proje);
                }
                else if (secim == "2")
                {
                    IsKalemiEkle(proje);
                }
                else if (secim == "3")
                {
                    TumunuListele(proje);
                }
                else if (secim == "4")
                {
                    Ara(proje);
                }
                else if (secim == "5")
                {
                    IsAta(proje);
                }
                else if (secim == "6")
                {
                    IsTamamla(proje);
                }
                else if (secim == "7")
                {
                    GecikenRaporuGoster(proje);
                }
                else if (secim == "0")
                {
                    VeriDeposu.Kaydet(proje, VeriDosyasi);
                    devamEt = false;
                    Console.WriteLine("Programdan çıkılıyor.");
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim. Lütfen 0 ile 7 arasında bir değer girin.");
                }
            }
            catch (GecersizIslemException ex)
            {
                Console.WriteLine($"Hata: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Beklenmeyen bir hata oluştu: {ex.Message}");
            }

            if (devamEt)
            {
                Console.WriteLine();
            }
        }
    }

    private static Proje ProjeYukleVeyaOlustur()
    {
        try
        {
            Proje? yuklenen = VeriDeposu.Yukle(VeriDosyasi);
            if (yuklenen != null)
            {
                Console.WriteLine("Kayıtlı veriler yüklendi.");
                Console.WriteLine();
                return yuklenen;
            }

            Proje yeniProje = new Proje("Görev ve Proje Takip");
            OrnekVerileriYukle(yeniProje);
            VeriDeposu.Kaydet(yeniProje, VeriDosyasi);
            return yeniProje;
        }
        catch (GecersizIslemException ex)
        {
            Console.WriteLine($"Uyarı: {ex.Message}");
            Proje yeniProje = new Proje("Görev ve Proje Takip");
            OrnekVerileriYukle(yeniProje);
            return yeniProje;
        }
    }

    private static void MenuyuGoster(string projeAdi)
    {
        Console.WriteLine($"=== {projeAdi} ===");
        Console.WriteLine("1. Çalışan ekle");
        Console.WriteLine("2. İş kalemi ekle");
        Console.WriteLine("3. Tümünü listele");
        Console.WriteLine("4. Ara");
        Console.WriteLine("5. İş ata");
        Console.WriteLine("6. İş tamamla");
        Console.WriteLine("7. Geciken işler raporu");
        Console.WriteLine("0. Çıkış");
        Console.Write("Seçiminiz: ");
    }

    private static void CalisanEkle(Proje proje)
    {
        Console.Write("Ad Soyad: ");
        string adSoyad = Console.ReadLine() ?? string.Empty;

        Console.Write("Unvan: ");
        string unvan = Console.ReadLine() ?? string.Empty;

        Calisan calisan = new Calisan(adSoyad, unvan);
        proje.CalisanEkle(calisan);
        VeriDeposu.Kaydet(proje, VeriDosyasi);
        Console.WriteLine($"Çalışan eklendi: {calisan}");
    }

    private static void IsKalemiEkle(Proje proje)
    {
        Console.WriteLine("İş türü seçin:");
        Console.WriteLine("1. Görev");
        Console.WriteLine("2. Hata Kaydı");
        Console.WriteLine("3. Araştırma");
        Console.Write("Tür: ");
        string turSecim = (Console.ReadLine() ?? string.Empty).Trim();

        if (turSecim != "1" && turSecim != "2" && turSecim != "3")
        {
            Console.WriteLine("Geçersiz iş türü seçimi.");
            return;
        }

        Console.Write("Başlık: ");
        string baslik = Console.ReadLine() ?? string.Empty;

        Console.Write("Açıklama: ");
        string aciklama = Console.ReadLine() ?? string.Empty;

        IsKalemi yeniIs;

        if (turSecim == "1")
        {
            int oncelik = SayiOku("Öncelik (1: Düşük, 2: Orta, 3: Yüksek): ");
            yeniIs = new Gorev(baslik, aciklama, oncelik);
        }
        else if (turSecim == "2")
        {
            Console.Write("Kritik mi? (E/H): ");
            string cevap = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();
            if (cevap != "E" && cevap != "H")
            {
                throw new GecersizIslemException("Lütfen yalnızca E veya H girin.");
            }

            bool kritikMi = cevap == "E";
            yeniIs = new HataKaydi(baslik, aciklama, kritikMi);
        }
        else
        {
            Console.Write("Araştırma Konusu: ");
            string konu = Console.ReadLine() ?? string.Empty;
            yeniIs = new Arastirma(baslik, aciklama, konu);
        }

        proje.IsKalemiEkle(yeniIs);
        VeriDeposu.Kaydet(proje, VeriDosyasi);
        Console.WriteLine($"İş kalemi eklendi: {yeniIs}");
    }

    private static void TumunuListele(Proje proje)
    {
        Console.WriteLine("--- Çalışanlar ---");
        if (proje.Calisanlar.Count == 0)
        {
            Console.WriteLine("Kayıtlı çalışan yok.");
        }
        else
        {
            foreach (Calisan calisan in proje.Calisanlar)
            {
                Console.WriteLine(calisan);
            }
        }

        Console.WriteLine();
        Console.WriteLine("--- İş Kalemleri ---");
        List<IsKalemi> isler = new List<IsKalemi>(proje.IsKalemleri);
        if (isler.Count == 0)
        {
            Console.WriteLine("Kayıtlı iş kalemi yok.");
            return;
        }

        foreach (IsKalemi isKalemi in isler)
        {
            Console.WriteLine(isKalemi);
        }
    }

    private static void Ara(Proje proje)
    {
        Console.Write("Aranacak metin: ");
        string metin = Console.ReadLine() ?? string.Empty;

        List<IAranabilir> sonuclar = proje.Ara(metin);
        if (sonuclar.Count == 0)
        {
            Console.WriteLine("Eşleşen kayıt bulunamadı.");
            return;
        }

        Console.WriteLine($"--- Arama Sonuçları ({sonuclar.Count}) ---");
        foreach (IAranabilir kayit in sonuclar)
        {
            Console.WriteLine(kayit);
        }
    }

    private static void IsAta(Proje proje)
    {
        TumunuListele(proje);
        Console.WriteLine();

        int isId = SayiOku("Atanacak iş ID: ");
        int calisanId = SayiOku("Çalışan ID: ");

        proje.Ata(isId, calisanId);
        VeriDeposu.Kaydet(proje, VeriDosyasi);
        Console.WriteLine($"#{isId} numaralı iş #{calisanId} numaralı çalışana atandı.");
    }

    private static void IsTamamla(Proje proje)
    {
        List<IsKalemi> isler = new List<IsKalemi>(proje.IsKalemleri);
        Console.WriteLine("--- İş Kalemleri ---");
        foreach (IsKalemi isKalemi in isler)
        {
            Console.WriteLine(isKalemi);
        }

        Console.WriteLine();
        int isId = SayiOku("Tamamlanacak iş ID: ");
        proje.Tamamla(isId);
        VeriDeposu.Kaydet(proje, VeriDosyasi);
        Console.WriteLine($"#{isId} numaralı iş tamamlandı.");
    }

    private static void GecikenRaporuGoster(Proje proje)
    {
        List<IsKalemi> gecikenler = proje.GecikenleriGetir();
        Console.WriteLine("--- Geciken İşler Raporu ---");

        if (gecikenler.Count == 0)
        {
            Console.WriteLine("Geciken iş kalemi bulunmuyor.");
            return;
        }

        foreach (IsKalemi isKalemi in gecikenler)
        {
            string atanan = "Atanmadı";
            if (isKalemi.AtananCalisan != null)
            {
                atanan = isKalemi.AtananCalisan.AdSoyad;
            }

            Console.WriteLine($"#{isKalemi.Id} | Tür: {isKalemi.TurAdi} | Başlık: {isKalemi.Baslik} | Son Tarih: {isKalemi.SonTarih:dd.MM.yyyy} | Atanan: {atanan}");
        }
    }

    private static int SayiOku(string mesaj)
    {
        Console.Write(mesaj);
        string girdi = (Console.ReadLine() ?? string.Empty).Trim();

        int deger;
        if (!int.TryParse(girdi, out deger))
        {
            throw new GecersizIslemException("Lütfen geçerli bir sayı girin.");
        }

        return deger;
    }

    private static void OrnekVerileriYukle(Proje proje)
    {
        Calisan calisan1 = new Calisan("Ayşe Yılmaz", "Backend Geliştirici");
        Calisan calisan2 = new Calisan("Mehmet Demir", "Frontend Geliştirici");
        Calisan calisan3 = new Calisan("Zeynep Kaya", "Test Uzmanı");

        proje.CalisanEkle(calisan1);
        proje.CalisanEkle(calisan2);
        proje.CalisanEkle(calisan3);

        Gorev gorev1 = new Gorev("Giriş ekranı tasarımı", "Kullanıcı giriş arayüzünün hazırlanması", 2);
        Gorev gorev2 = new Gorev("Veritabanı şeması", "Tablo ilişkilerinin oluşturulması", 3, DateTime.Today.AddDays(-6));
        HataKaydi hata1 = new HataKaydi("Ödeme sayfası çökmesi", "Boş kart numarasında hata alınıyor", true, DateTime.Today.AddDays(-4));
        HataKaydi hata2 = new HataKaydi("Menü hizalama sorunu", "Küçük ekranlarda kayma oluşuyor", false);
        Arastirma arastirma1 = new Arastirma("Önbellek çözümleri", "Redis ve bellek içi önbellek karşılaştırması", "Önbellekleme", DateTime.Today.AddDays(-18));

        proje.IsKalemiEkle(gorev1);
        proje.IsKalemiEkle(gorev2);
        proje.IsKalemiEkle(hata1);
        proje.IsKalemiEkle(hata2);
        proje.IsKalemiEkle(arastirma1);

        proje.Ata(gorev2.Id, calisan1.Id);
        proje.Ata(hata1.Id, calisan2.Id);
        proje.Ata(arastirma1.Id, calisan3.Id);
    }
}
