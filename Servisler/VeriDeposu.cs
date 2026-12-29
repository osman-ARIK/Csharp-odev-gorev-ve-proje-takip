using System.Text.Encodings.Web;
using System.Text.Json;
using GorevTakipUygulamasi.Hatalar;
using GorevTakipUygulamasi.Modeller;

namespace GorevTakipUygulamasi.Servisler;

public static class VeriDeposu
{
    private static readonly JsonSerializerOptions JsonAyarlari = new()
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

        var veri = new ProjeVerisiDto
        {
            Ad = proje.Ad,
            Calisanlar = proje.Calisanlar.Select(c => new CalisanDto
            {
                Id = c.Id,
                AdSoyad = c.AdSoyad,
                Unvan = c.Unvan
            }).ToList(),
            IsKalemleri = proje.IsKalemleri.Select(IsDtoOlustur).ToList()
        };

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
            ProjeVerisiDto? veri = JsonSerializer.Deserialize<ProjeVerisiDto>(json, JsonAyarlari);
            if (veri == null)
            {
                throw new GecersizIslemException("Veri dosyası okunamadı.");
            }

            var proje = new Proje(veri.Ad);

            foreach (CalisanDto calisanDto in veri.Calisanlar)
            {
                var calisan = new Calisan(calisanDto.AdSoyad, calisanDto.Unvan);
                calisan.IdAyarla(calisanDto.Id);
                proje.CalisanEkle(calisan);
            }

            foreach (IsKalemiDto isDto in veri.IsKalemleri)
            {
                IsKalemi isKalemi = IsKalemiOlustur(isDto);
                isKalemi.IdAyarla(isDto.Id);
                proje.KayitliIsKalemiYukle(isKalemi, isDto.AtananCalisanId, isDto.Durum);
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

    private static IsKalemiDto IsDtoOlustur(IsKalemi isKalemi)
    {
        var dto = new IsKalemiDto
        {
            Id = isKalemi.Id,
            Baslik = isKalemi.Baslik,
            Aciklama = isKalemi.Aciklama,
            OlusturmaTarihi = isKalemi.OlusturmaTarihi,
            Durum = isKalemi.Durum,
            AtananCalisanId = isKalemi.AtananCalisan?.Id
        };

        switch (isKalemi)
        {
            case Gorev gorev:
                dto.Tur = "Gorev";
                dto.Oncelik = gorev.Oncelik;
                break;
            case HataKaydi hata:
                dto.Tur = "HataKaydi";
                dto.KritikMi = hata.KritikMi;
                break;
            case Arastirma arastirma:
                dto.Tur = "Arastirma";
                dto.Konu = arastirma.Konu;
                break;
            default:
                throw new GecersizIslemException("Desteklenmeyen iş kalemi türü.");
        }

        return dto;
    }

    private static IsKalemi IsKalemiOlustur(IsKalemiDto dto)
    {
        return dto.Tur switch
        {
            "Gorev" => new Gorev(dto.Baslik, dto.Aciklama, dto.Oncelik ?? 1, dto.OlusturmaTarihi),
            "HataKaydi" => new HataKaydi(dto.Baslik, dto.Aciklama, dto.KritikMi ?? false, dto.OlusturmaTarihi),
            "Arastirma" => new Arastirma(dto.Baslik, dto.Aciklama, dto.Konu ?? string.Empty, dto.OlusturmaTarihi),
            _ => throw new GecersizIslemException($"Bilinmeyen iş kalemi türü: {dto.Tur}")
        };
    }

    private sealed class ProjeVerisiDto
    {
        public string Ad { get; set; } = string.Empty;
        public List<CalisanDto> Calisanlar { get; set; } = new();
        public List<IsKalemiDto> IsKalemleri { get; set; } = new();
    }

    private sealed class CalisanDto
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string Unvan { get; set; } = string.Empty;
    }

    private sealed class IsKalemiDto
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
