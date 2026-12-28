using GorevTakipUygulamasi.Hatalar;

namespace GorevTakipUygulamasi.Modeller;

public class Gorev : IsKalemi
{
    private int _oncelik;

    public int Oncelik
    {
        get => _oncelik;
        set
        {
            if (value < 1 || value > 3)
            {
                throw new GecersizIslemException("Öncelik değeri 1, 2 veya 3 olmalıdır.");
            }

            _oncelik = value;
        }
    }

    public override string TurAdi => "Görev";

    public Gorev(string baslik, string aciklama, int oncelik, DateTime? olusturmaTarihi = null)
        : base(baslik, aciklama, olusturmaTarihi)
    {
        Oncelik = oncelik;
    }

    public override int TeslimSuresiGun()
    {
        return Oncelik switch
        {
            3 => 3,
            2 => 7,
            _ => 14
        };
    }

    public override string ToString()
    {
        string oncelikMetni = Oncelik switch
        {
            3 => "Yüksek",
            2 => "Orta",
            _ => "Düşük"
        };

        return $"{base.ToString()} | Öncelik: {oncelikMetni}";
    }
}
