using System.Text.Encodings.Web;
using System.Text.Json;
using GorevTakipUygulamasi.Hatalar;
using GorevTakipUygulamasi.Modeller;

namespace GorevTakipUygulamasi.Servisler;

public static class VeriDeposu
{
    private static readonly JsonSerializerOptions JsonAyarlari = new JsonSerializerOptions
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static void Kaydet(Proje proje, string dosyaYolu)
    {
        if (proje == null)
        {
            throw new GecersizIslemException("Kaydedilecek proje boş olamaz.");
        }

        ProjeVerisi veri = new ProjeVerisi();
        veri.Ad = proje.Ad;

        foreach (Calisan calisan in proje.Calisanlar)
        {
            CalisanVerisi calisanVerisi = new CalisanVerisi();
            calisanVerisi.Id = calisan.Id;
            calisanVerisi.AdSoyad = calisan.AdSoyad;
            calisanVerisi.Unvan = calisan.Unvan;
            veri.Calisanlar.Add(calisanVerisi);
        }

        foreach (IsKalemi isKalemi in proje.IsKalemleri)
        {
            IsKalemiVerisi isVerisi = IsVerisiOlustur(isKalemi);
            veri.IsKalemleri.Add(isVerisi);
        }

        string json = JsonSerializer.Serialize(veri, JsonAyarlari);
        File.WriteAllText(dosyaYolu, json);
    }

    public static Proje? Yukle(string dosyaYolu)
    {
        if (!File.Exists(dosyaYolu))
        {
            return null;
        }

        try
        {
            string json = File.ReadAllText(dosyaYolu);
            ProjeVerisi? veri = JsonSerializer.Deserialize<ProjeVerisi>(json, JsonAyarlari);
            if (veri == null)
            {
                throw new GecersizIslemException("Veri dosyası okunamadı.");
            }

            Proje proje = new Proje(veri.Ad);

            foreach (CalisanVerisi calisanVerisi in veri.Calisanlar)
            {
                Calisan calisan = new Calisan(calisanVerisi.AdSoyad, calisanVerisi.Unvan);
                calisan.IdAyarla(calisanVerisi.Id);
                proje.CalisanEkle(calisan);
            }

            foreach (IsKalemiVerisi isVerisi in veri.IsKalemleri)
            {
                IsKalemi isKalemi = IsKalemiOlustur(isVerisi);
                isKalemi.IdAyarla(isVerisi.Id);
                proje.KayitliIsKalemiYukle(isKalemi, isVerisi.AtananCalisanId, isVerisi.Durum);
            }

            return proje;
        }
        catch (GecersizIslemException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new GecersizIslemException("Veri dosyası bozuk olduğu için yüklenemedi.", ex);
        }
    }

    private static IsKalemiVerisi IsVerisiOlustur(IsKalemi isKalemi)
    {
        IsKalemiVerisi veri = new IsKalemiVerisi();
        veri.Id = isKalemi.Id;
        veri.Baslik = isKalemi.Baslik;
        veri.Aciklama = isKalemi.Aciklama;
        veri.OlusturmaTarihi = isKalemi.OlusturmaTarihi;
        veri.Durum = isKalemi.Durum;

        if (isKalemi.AtananCalisan != null)
        {
            veri.AtananCalisanId = isKalemi.AtananCalisan.Id;
        }

        if (isKalemi is Gorev gorev)
        {
            veri.Tur = "Gorev";
            veri.Oncelik = gorev.Oncelik;
        }
        else if (isKalemi is HataKaydi hata)
        {
            veri.Tur = "HataKaydi";
            veri.KritikMi = hata.KritikMi;
        }
        else if (isKalemi is Arastirma arastirma)
        {
            veri.Tur = "Arastirma";
            veri.Konu = arastirma.Konu;
        }
        else
        {
            throw new GecersizIslemException("Desteklenmeyen iş kalemi türü.");
        }

        return veri;
    }

    private static IsKalemi IsKalemiOlustur(IsKalemiVerisi veri)
    {
        if (veri.Tur == "Gorev")
        {
            int oncelik = 1;
            if (veri.Oncelik.HasValue)
            {
                oncelik = veri.Oncelik.Value;
            }

            return new Gorev(veri.Baslik, veri.Aciklama, oncelik, veri.OlusturmaTarihi);
        }
        else if (veri.Tur == "HataKaydi")
        {
            bool kritik = false;
            if (veri.KritikMi.HasValue)
            {
                kritik = veri.KritikMi.Value;
            }

            return new HataKaydi(veri.Baslik, veri.Aciklama, kritik, veri.OlusturmaTarihi);
        }
        else if (veri.Tur == "Arastirma")
        {
            string konu = string.Empty;
            if (veri.Konu != null)
            {
                konu = veri.Konu;
            }

            return new Arastirma(veri.Baslik, veri.Aciklama, konu, veri.OlusturmaTarihi);
        }
        else
        {
            throw new GecersizIslemException($"Bilinmeyen iş kalemi türü: {veri.Tur}");
        }
    }

    private class ProjeVerisi
    {
        public string Ad { get; set; } = string.Empty;
        public List<CalisanVerisi> Calisanlar { get; set; } = new List<CalisanVerisi>();
        public List<IsKalemiVerisi> IsKalemleri { get; set; } = new List<IsKalemiVerisi>();
    }

    private class CalisanVerisi
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Unvan { get; set; } = string.Empty;
    }

    private class IsKalemiVerisi
    {
        public int Id { get; set; }
        public string Tur { get; set; } = string.Empty;
        public string Baslik { get; set; } = string.Empty;
        public string Aciklama { get; set; } = string.Empty;
        public DateTime OlusturmaTarihi { get; set; }
        public IsDurumu Durum { get; set; }
        public int? AtananCalisanId { get; set; }
        public int? Oncelik { get; set; }
        public bool? KritikMi { get; set; }
        public string? Konu { get; set; }
    }
}
