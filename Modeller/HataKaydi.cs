namespace GorevTakipUygulamasi.Modeller;

public class HataKaydi : IsKalemi
{
    private bool _kritikMi;

    public bool KritikMi
    {
        get { return _kritikMi; }
        set { _kritikMi = value; }
    }

    public override string TurAdi
    {
        get { return "Hata Kaydı"; }
    }

    public HataKaydi(string baslik, string aciklama, bool kritikMi, DateTime? olusturmaTarihi = null)
        : base(baslik, aciklama, olusturmaTarihi)
    {
        KritikMi = kritikMi;
    }

    public override int TeslimSuresiGun()
    {
        if (KritikMi)
        {
            return 1;
        }
        else
        {
            return 3;
        }
    }

    public override string ToString()
    {
        string seviye = "Normal";
        if (KritikMi)
        {
            seviye = "Kritik";
        }

        return $"{base.ToString()} | Seviye: {seviye}";
    }
}
