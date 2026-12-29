using GorevTakipUygulamasi.Arayuzler;
using GorevTakipUygulamasi.Hatalar;

namespace GorevTakipUygulamasi.Modeller;

public abstract class IsKalemi : IAranabilir
{
    private static int _sonrakiId = 1;
    private int _id;
    private string _baslik = string.Empty;
    private string _aciklama = string.Empty;
    private readonly DateTime _olusturmaTarihi;
    private IsDurumu _durum;
    private Calisan? _atananCalisan;

    public int Id
    {
        get { return _id; }
    }

    public string Baslik
    {
        get { return _baslik; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new GecersizIslemException("İş kalemi başlığı boş olamaz.");
            }

            _baslik = value.Trim();
        }
    }

    public string Aciklama
    {
        get { return _aciklama; }
        set
        {
            if (value == null)
            {
                _aciklama = string.Empty;
            }
            else
            {
                _aciklama = value.Trim();
            }
        }
    }

    public DateTime OlusturmaTarihi
    {
        get { return _olusturmaTarihi; }
    }

    public IsDurumu Durum
    {
        get { return _durum; }
        internal set { _durum = value; }
    }

    public Calisan? AtananCalisan
    {
        get { return _atananCalisan; }
        internal set { _atananCalisan = value; }
    }

    public virtual string TurAdi
    {
        get { return GetType().Name; }
    }

    public DateTime SonTarih
    {
        get { return OlusturmaTarihi.AddDays(TeslimSuresiGun()); }
    }

    protected IsKalemi(string baslik, string aciklama, DateTime? olusturmaTarihi = null)
    {
        Baslik = baslik;
        Aciklama = aciklama;

        if (olusturmaTarihi.HasValue)
        {
            _olusturmaTarihi = olusturmaTarihi.Value;
        }
        else
        {
            _olusturmaTarihi = DateTime.Now;
        }

        _durum = IsDurumu.Yapilacak;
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

    public abstract int TeslimSuresiGun();

    public bool GeciktiMi()
    {
        if (Durum != IsDurumu.Tamamlandi && DateTime.Today > SonTarih.Date)
        {
            return true;
        }

        return false;
    }

    public bool Eslesir(string metin)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            return false;
        }

        string aranan = metin.Trim();

        if (Baslik.Contains(aranan, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (Aciklama.Contains(aranan, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return false;
    }

    public override string ToString()
    {
        string atanan = "Atanmadı";
        if (AtananCalisan != null)
        {
            atanan = AtananCalisan.AdSoyad;
        }

        string gecikme = "";
        if (GeciktiMi())
        {
            gecikme = " | GECİKTİ";
        }

        return $"#{Id} [{TurAdi}] {Baslik} | Durum: {Durum} | Son Tarih: {SonTarih:dd.MM.yyyy} | Atanan: {atanan}{gecikme}";
    }
}
