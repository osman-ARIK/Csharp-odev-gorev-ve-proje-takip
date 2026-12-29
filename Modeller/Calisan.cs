using GorevTakipUygulamasi.Arayuzler;
using GorevTakipUygulamasi.Hatalar;

namespace GorevTakipUygulamasi.Modeller;

public class Calisan : IAranabilir
{
    private static int _sonrakiId = 1;
    private int _id;
    private string _adSoyad = string.Empty;
    private string _unvan = string.Empty;
    private readonly List<IsKalemi> _atananIsler = new List<IsKalemi>();

    public int Id
    {
        get { return _id; }
    }

    public string AdSoyad
    {
        get { return _adSoyad; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new GecersizIslemException("Çalışan adı boş olamaz.");
            }

            _adSoyad = value.Trim();
        }
    }

    public string Unvan
    {
        get { return _unvan; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new GecersizIslemException("Çalışan unvanı boş olamaz.");
            }

            _unvan = value.Trim();
        }
    }

    public IReadOnlyList<IsKalemi> AtananIsler
    {
        get { return _atananIsler.AsReadOnly(); }
    }

    public Calisan(string adSoyad, string unvan)
    {
        AdSoyad = adSoyad;
        Unvan = unvan;
        _id = _sonrakiId;
        _sonrakiId++;
    }

    internal void IdAyarla(int id)
    {
        _id = id;
        if (_sonrakiId <= id)
        {
            _sonrakiId = id + 1;
        }
    }

    internal void IsEkle(IsKalemi isKalemi)
    {
        if (!_atananIsler.Contains(isKalemi))
        {
            _atananIsler.Add(isKalemi);
        }
    }

    internal void IsKaldir(IsKalemi isKalemi)
    {
        _atananIsler.Remove(isKalemi);
    }

    public int TamamlanmamisIsSayisi()
    {
        int sayac = 0;

        foreach (IsKalemi isKalemi in _atananIsler)
        {
            if (isKalemi.Durum != IsDurumu.Tamamlandi)
            {
                sayac++;
            }
        }

        return sayac;
    }

    public bool Eslesir(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            return false;
        }

        string aranan = metin.Trim();

        if (AdSoyad.Contains(aranan, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (Unvan.Contains(aranan, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return false;
    }

    public override string ToString()
    {
        return $"#{Id} | {AdSoyad} - {Unvan} | Aktif İş: {TamamlanmamisIsSayisi()}";
    }
}
