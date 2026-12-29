using GorevTakipUygulamasi.Arayuzler;
using GorevTakipUygulamasi.Hatalar;
using GorevTakipUygulamasi.Modeller;

namespace GorevTakipUygulamasi.Servisler;

public class Proje
{
    private const int MaksimumAktifIsSayisi = 5;
    private string _ad = string.Empty;
    private readonly List<Calisan> _calisanlar = new List<Calisan>();
    private readonly List<IsKalemi> _isKalemleri = new List<IsKalemi>();

    public string Ad
    {
        get { return _ad; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new GecersizIslemException("Proje adı boş olamaz.");
            }

            _ad = value.Trim();
        }
    }

    public IReadOnlyList<Calisan> Calisanlar
    {
        get { return _calisanlar.AsReadOnly(); }
    }

    public IReadOnlyList<IsKalemi> IsKalemleri
    {
        get { return _isKalemleri.AsReadOnly(); }
    }

    public Proje(string ad)
    {
        Ad = ad;
    }

    public void CalisanEkle(Calisan calisan)
    {
        if (calisan == null)
        {
            throw new GecersizIslemException("Eklenecek çalışan boş olamaz.");
        }

        _calisanlar.Add(calisan);
    }

    public void IsKalemiEkle(IsKalemi isKalemi)
    {
        if (isKalemi == null)
        {
            throw new GecersizIslemException("Eklenecek iş kalemi boş olamaz.");
        }

        _isKalemleri.Add(isKalemi);
    }

    public List<IAranabilir> Ara(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            throw new GecersizIslemException("Arama metni boş olamaz.");
        }

        List<IAranabilir> sonuclar = new List<IAranabilir>();

        foreach (Calisan calisan in _calisanlar)
        {
            if (calisan.Eslesir(metin))
            {
                sonuclar.Add(calisan);
            }
        }

        foreach (IsKalemi isKalemi in _isKalemleri)
        {
            if (isKalemi.Eslesir(metin))
            {
                sonuclar.Add(isKalemi);
            }
        }

        return sonuclar;
    }

    public void Ata(int isId, int calisanId)
    {
        IsKalemi? isKalemi = IsKalemiBul(isId);
        if (isKalemi == null)
        {
            throw new GecersizIslemException($"#{isId} numaralı iş kalemi bulunamadı.");
        }

        Calisan? calisan = CalisanBul(calisanId);
        if (calisan == null)
        {
            throw new GecersizIslemException($"#{calisanId} numaralı çalışan bulunamadı.");
        }

        if (isKalemi.Durum == IsDurumu.Tamamlandi)
        {
            throw new GecersizIslemException("Tamamlanmış bir iş yeniden atanamaz.");
        }

        if (isKalemi.AtananCalisan == calisan)
        {
            throw new GecersizIslemException("Bu iş zaten seçilen çalışana atanmış.");
        }

        if (calisan.TamamlanmamisIsSayisi() >= MaksimumAktifIsSayisi)
        {
            throw new GecersizIslemException($"{calisan.AdSoyad} aynı anda en fazla {MaksimumAktifIsSayisi} tamamlanmamış iş alabilir.");
        }

        if (isKalemi.AtananCalisan != null)
        {
            isKalemi.AtananCalisan.IsKaldir(isKalemi);
        }

        isKalemi.AtananCalisan = calisan;
        isKalemi.Durum = IsDurumu.DevamEdiyor;
        calisan.IsEkle(isKalemi);
    }

    public void Tamamla(int isId)
    {
        IsKalemi? isKalemi = IsKalemiBul(isId);
        if (isKalemi == null)
        {
            throw new GecersizIslemException($"#{isId} numaralı iş kalemi bulunamadı.");
        }

        if (isKalemi.AtananCalisan == null)
        {
            throw new GecersizIslemException("Atanmamış bir iş tamamlanamaz.");
        }

        if (isKalemi.Durum == IsDurumu.Tamamlandi)
        {
            throw new GecersizIslemException("Bu iş zaten tamamlanmış.");
        }

        isKalemi.Durum = IsDurumu.Tamamlandi;
    }

    public List<IsKalemi> GecikenleriGetir()
    {
        List<IsKalemi> gecikenler = new List<IsKalemi>();

        foreach (IsKalemi isKalemi in _isKalemleri)
        {
            if (isKalemi.GeciktiMi())
            {
                gecikenler.Add(isKalemi);
            }
        }

        return gecikenler;
    }

    internal void KayitliIsKalemiYukle(IsKalemi isKalemi, int? atananCalisanId, IsDurumu durum)
    {
        _isKalemleri.Add(isKalemi);

        if (atananCalisanId.HasValue)
        {
            Calisan? calisan = CalisanBul(atananCalisanId.Value);
            if (calisan != null)
            {
                isKalemi.AtananCalisan = calisan;
                calisan.IsEkle(isKalemi);
            }
        }

        isKalemi.Durum = durum;
    }

    private IsKalemi? IsKalemiBul(int isId)
    {
        foreach (IsKalemi isKalemi in _isKalemleri)
        {
            if (isKalemi.Id == isId)
            {
                return isKalemi;
            }
        }

        return null;
    }

    private Calisan? CalisanBul(int calisanId)
    {
        foreach (Calisan calisan in _calisanlar)
        {
            if (calisan.Id == calisanId)
            {
                return calisan;
            }
        }

        return null;
    }
}
