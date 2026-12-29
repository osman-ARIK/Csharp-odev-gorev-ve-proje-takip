using GorevTakipUygulamasi.Hatalar;
using GorevTakipUygulamasi.Modeller;
using GorevTakipUygulamasi.Servisler;

namespace GorevTakipUI;

public class AnaForm : Form
{
    private const string VeriDosyasi = "veriler.json";
    private readonly Proje _proje;

    private readonly ComboBox _cmbDurumFiltre = new();
    private readonly ListBox _lstIsler = new();
    private readonly ComboBox _cmbTur = new();
    private readonly TextBox _txtBaslik = new();
    private readonly TextBox _txtAciklama = new();
    private readonly Label _lblOncelik = new();
    private readonly ComboBox _cmbOncelik = new();
    private readonly CheckBox _chkKritik = new();
    private readonly Label _lblKonu = new();
    private readonly TextBox _txtKonu = new();
    private readonly ComboBox _cmbAtanacakCalisan = new();

    private readonly ListBox _lstCalisanlar = new();
    private readonly TextBox _txtAdSoyad = new();
    private readonly TextBox _txtUnvan = new();

    private readonly TextBox _txtArama = new();
    private readonly ListBox _lstAramaSonuclari = new();

    private readonly ListBox _lstGecikenler = new();

    public AnaForm()
    {
        _proje = ProjeYukleVeyaOlustur();
        ArayuzuHazirla();
        TurAlanlariniGuncelle();
        ListeleriYenile();
    }

    private static Proje ProjeYukleVeyaOlustur()
    {
        try
        {
            Proje? yuklenen = VeriDeposu.Yukle(VeriDosyasi);
            if (yuklenen != null)
            {
                return yuklenen;
            }
        }
        catch (GecersizIslemException ex)
        {
            MessageBox.Show(ex.Message, "Veri Yükleme Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        var proje = new Proje("Görev ve Proje Takip");
        OrnekVerileriYukle(proje);
        VeriDeposu.Kaydet(proje, VeriDosyasi);
        return proje;
    }

    private static void OrnekVerileriYukle(Proje proje)
    {
        var calisan1 = new Calisan("Ayşe Yılmaz", "Backend Geliştirici");
        var calisan2 = new Calisan("Mehmet Demir", "Frontend Geliştirici");
        var calisan3 = new Calisan("Zeynep Kaya", "Test Uzmanı");

        proje.CalisanEkle(calisan1);
        proje.CalisanEkle(calisan2);
        proje.CalisanEkle(calisan3);

        var gorev1 = new Gorev("Giriş ekranı tasarımı", "Kullanıcı giriş arayüzünün hazırlanması", 2);
        var gorev2 = new Gorev("Veritabanı şeması", "Tablo ilişkilerinin oluşturulması", 3, DateTime.Today.AddDays(-6));
        var hata1 = new HataKaydi("Ödeme sayfası çökmesi", "Boş kart numarasında hata alınıyor", true, DateTime.Today.AddDays(-4));
        var hata2 = new HataKaydi("Menü hizalama sorunu", "Küçük ekranlarda kayma oluşuyor", false);
        var arastirma1 = new Arastirma("Önbellek çözümleri", "Redis ve bellek içi önbellek karşılaştırması", "Önbellekleme", DateTime.Today.AddDays(-18));

        proje.IsKalemiEkle(gorev1);
        proje.IsKalemiEkle(gorev2);
        proje.IsKalemiEkle(hata1);
        proje.IsKalemiEkle(hata2);
        proje.IsKalemiEkle(arastirma1);

        proje.Ata(gorev2.Id, calisan1.Id);
        proje.Ata(hata1.Id, calisan2.Id);
        proje.Ata(arastirma1.Id, calisan3.Id);
    }

    private void ArayuzuHazirla()
    {
        Text = _proje.Ad;
        Width = 980;
        Height = 620;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(880, 560);

        var tabControl = new TabControl { Dock = DockStyle.Fill };
        tabControl.TabPages.Add(IsKalemleriSekmesiOlustur());
        tabControl.TabPages.Add(CalisanlarSekmesiOlustur());
        tabControl.TabPages.Add(AramaSekmesiOlustur());
        tabControl.TabPages.Add(RaporSekmesiOlustur());

        Controls.Add(tabControl);
    }

    private TabPage IsKalemleriSekmesiOlustur()
    {
        var sayfa = new TabPage("İş Kalemleri") { Padding = new Padding(12) };

        var lblFiltre = new Label { Text = "Durum Filtresi:", Location = new Point(12, 14), AutoSize = true };
        _cmbDurumFiltre.Location = new Point(112, 10);
        _cmbDurumFiltre.Size = new Size(180, 25);
        _cmbDurumFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbDurumFiltre.Items.AddRange(["Tümü", "Yapılacak", "Devam Ediyor", "Tamamlandı"]);
        _cmbDurumFiltre.SelectedIndex = 0;
        _cmbDurumFiltre.SelectedIndexChanged += (_, _) => ListeleriYenile();

        _lstIsler.Location = new Point(12, 42);
        _lstIsler.Size = new Size(915, 190);
        _lstIsler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        var grpIslem = new GroupBox
        {
            Text = "Seçili İş Kalemi İşlemleri",
            Location = new Point(12, 242),
            Size = new Size(915, 65),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        var lblCalisanSec = new Label { Text = "Çalışan:", Location = new Point(12, 26), AutoSize = true };
        _cmbAtanacakCalisan.Location = new Point(70, 22);
        _cmbAtanacakCalisan.Size = new Size(310, 25);
        _cmbAtanacakCalisan.DropDownStyle = ComboBoxStyle.DropDownList;

        var btnAta = new Button { Text = "Ata", Location = new Point(395, 21), Size = new Size(100, 28) };
        btnAta.Click += (_, _) => SeciliIsiAta();

        var btnTamamla = new Button { Text = "Tamamla", Location = new Point(505, 21), Size = new Size(120, 28) };
        btnTamamla.Click += (_, _) => SeciliIsiTamamla();

        grpIslem.Controls.AddRange([lblCalisanSec, _cmbAtanacakCalisan, btnAta, btnTamamla]);

        var grpEkle = new GroupBox
        {
            Text = "Yeni İş Kalemi Ekle",
            Location = new Point(12, 318),
            Size = new Size(915, 195),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        var lblTur = new Label { Text = "Tür:", Location = new Point(12, 28), AutoSize = true };
        _cmbTur.Location = new Point(100, 24);
        _cmbTur.Size = new Size(180, 25);
        _cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbTur.Items.AddRange(["Görev", "Hata Kaydı", "Araştırma"]);
        _cmbTur.SelectedIndex = 0;
        _cmbTur.SelectedIndexChanged += (_, _) => TurAlanlariniGuncelle();

        var lblBaslik = new Label { Text = "Başlık:", Location = new Point(12, 64), AutoSize = true };
        _txtBaslik.Location = new Point(100, 60);
        _txtBaslik.Size = new Size(340, 25);

        var lblAciklama = new Label { Text = "Açıklama:", Location = new Point(12, 100), AutoSize = true };
        _txtAciklama.Location = new Point(100, 96);
        _txtAciklama.Size = new Size(340, 52);
        _txtAciklama.Multiline = true;

        _lblOncelik.Text = "Öncelik:";
        _lblOncelik.Location = new Point(470, 28);
        _lblOncelik.AutoSize = true;
        _cmbOncelik.Location = new Point(545, 24);
        _cmbOncelik.Size = new Size(180, 25);
        _cmbOncelik.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbOncelik.Items.AddRange(["1 - Düşük", "2 - Orta", "3 - Yüksek"]);
        _cmbOncelik.SelectedIndex = 1;

        _chkKritik.Text = "Kritik hata";
        _chkKritik.Location = new Point(470, 26);
        _chkKritik.AutoSize = true;

        _lblKonu.Text = "Konu:";
        _lblKonu.Location = new Point(470, 28);
        _lblKonu.AutoSize = true;
        _txtKonu.Location = new Point(545, 24);
        _txtKonu.Size = new Size(250, 25);

        var btnIsEkle = new Button { Text = "İş Kalemi Ekle", Location = new Point(470, 96), Size = new Size(150, 34) };
        btnIsEkle.Click += (_, _) => YeniIsKalemiEkle();

        grpEkle.Controls.AddRange([
            lblTur, _cmbTur, lblBaslik, _txtBaslik, lblAciklama, _txtAciklama,
            _lblOncelik, _cmbOncelik, _chkKritik, _lblKonu, _txtKonu, btnIsEkle
        ]);

        sayfa.Controls.AddRange([lblFiltre, _cmbDurumFiltre, _lstIsler, grpIslem, grpEkle]);
        return sayfa;
    }

    private TabPage CalisanlarSekmesiOlustur()
    {
        var sayfa = new TabPage("Çalışanlar") { Padding = new Padding(12) };

        _lstCalisanlar.Location = new Point(12, 12);
        _lstCalisanlar.Size = new Size(915, 320);
        _lstCalisanlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        var grpEkle = new GroupBox
        {
            Text = "Yeni Çalışan Ekle",
            Location = new Point(12, 346),
            Size = new Size(915, 110),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        var lblAdSoyad = new Label { Text = "Ad Soyad:", Location = new Point(12, 34), AutoSize = true };
        _txtAdSoyad.Location = new Point(90, 30);
        _txtAdSoyad.Size = new Size(240, 25);

        var lblUnvan = new Label { Text = "Unvan:", Location = new Point(360, 34), AutoSize = true };
        _txtUnvan.Location = new Point(420, 30);
        _txtUnvan.Size = new Size(240, 25);

        var btnEkle = new Button { Text = "Çalışan Ekle", Location = new Point(685, 28), Size = new Size(130, 30) };
        btnEkle.Click += (_, _) => YeniCalisanEkle();

        grpEkle.Controls.AddRange([lblAdSoyad, _txtAdSoyad, lblUnvan, _txtUnvan, btnEkle]);
        sayfa.Controls.AddRange([_lstCalisanlar, grpEkle]);
        return sayfa;
    }

    private TabPage AramaSekmesiOlustur()
    {
        var sayfa = new TabPage("Arama") { Padding = new Padding(12) };

        var lblAra = new Label { Text = "Aranacak metin:", Location = new Point(12, 18), AutoSize = true };
        _txtArama.Location = new Point(125, 14);
        _txtArama.Size = new Size(360, 25);

        var btnAra = new Button { Text = "Ara", Location = new Point(500, 12), Size = new Size(110, 28) };
        btnAra.Click += (_, _) => AramaYap();

        _lstAramaSonuclari.Location = new Point(12, 54);
        _lstAramaSonuclari.Size = new Size(915, 455);
        _lstAramaSonuclari.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        sayfa.Controls.AddRange([lblAra, _txtArama, btnAra, _lstAramaSonuclari]);
        return sayfa;
    }

    private TabPage RaporSekmesiOlustur()
    {
        var sayfa = new TabPage("Geciken İşler Raporu") { Padding = new Padding(12) };

        var btnYenile = new Button { Text = "Raporu Yenile", Location = new Point(12, 12), Size = new Size(130, 30) };
        btnYenile.Click += (_, _) => ListeleriYenile();

        _lstGecikenler.Location = new Point(12, 54);
        _lstGecikenler.Size = new Size(915, 455);
        _lstGecikenler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        sayfa.Controls.AddRange([btnYenile, _lstGecikenler]);
        return sayfa;
    }

    private void TurAlanlariniGuncelle()
    {
        int secim = _cmbTur.SelectedIndex;
        bool gorev = secim == 0;
        bool hata = secim == 1;
        bool arastirma = secim == 2;

        _lblOncelik.Visible = gorev;
        _cmbOncelik.Visible = gorev;
        _chkKritik.Visible = hata;
        _lblKonu.Visible = arastirma;
        _txtKonu.Visible = arastirma;
    }

    private void ListeleriYenile()
    {
        _lstIsler.Items.Clear();
        int filtreIndex = _cmbDurumFiltre.SelectedIndex;
        foreach (IsKalemi isKalemi in _proje.IsKalemleri)
        {
            bool goster = filtreIndex switch
            {
                1 => isKalemi.Durum == IsDurumu.Yapilacak,
                2 => isKalemi.Durum == IsDurumu.DevamEdiyor,
                3 => isKalemi.Durum == IsDurumu.Tamamlandi,
                _ => true
            };

            if (goster)
            {
                _lstIsler.Items.Add(isKalemi);
            }
        }

        _lstCalisanlar.Items.Clear();
        _cmbAtanacakCalisan.Items.Clear();
        foreach (Calisan calisan in _proje.Calisanlar)
        {
            _lstCalisanlar.Items.Add(calisan);
            _cmbAtanacakCalisan.Items.Add(calisan);
        }

        if (_cmbAtanacakCalisan.Items.Count > 0)
        {
            _cmbAtanacakCalisan.SelectedIndex = 0;
        }

        _lstGecikenler.Items.Clear();
        foreach (IsKalemi geciken in _proje.GecikenleriGetir())
        {
            string atanan = geciken.AtananCalisan != null ? geciken.AtananCalisan.AdSoyad : "Atanmadı";
            _lstGecikenler.Items.Add($"#{geciken.Id} | Tür: {geciken.TurAdi} | Başlık: {geciken.Baslik} | Son Tarih: {geciken.SonTarih:dd.MM.yyyy} | Atanan: {atanan}");
        }
    }

    private void YeniCalisanEkle()
    {
        IslemCalistir(() =>
        {
            var calisan = new Calisan(_txtAdSoyad.Text, _txtUnvan.Text);
            _proje.CalisanEkle(calisan);
            VeriDeposu.Kaydet(_proje, VeriDosyasi);
            _txtAdSoyad.Clear();
            _txtUnvan.Clear();
            ListeleriYenile();
            MessageBox.Show($"Çalışan eklendi: {calisan.AdSoyad}", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void YeniIsKalemiEkle()
    {
        IslemCalistir(() =>
        {
            IsKalemi yeniIs = _cmbTur.SelectedIndex switch
            {
                0 => new Gorev(_txtBaslik.Text, _txtAciklama.Text, _cmbOncelik.SelectedIndex + 1),
                1 => new HataKaydi(_txtBaslik.Text, _txtAciklama.Text, _chkKritik.Checked),
                _ => new Arastirma(_txtBaslik.Text, _txtAciklama.Text, _txtKonu.Text)
            };

            _proje.IsKalemiEkle(yeniIs);
            VeriDeposu.Kaydet(_proje, VeriDosyasi);
            _txtBaslik.Clear();
            _txtAciklama.Clear();
            _txtKonu.Clear();
            _chkKritik.Checked = false;
            ListeleriYenile();
            MessageBox.Show($"İş kalemi eklendi: {yeniIs.Baslik}", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private void SeciliIsiAta()
    {
        IslemCalistir(() =>
        {
            if (_lstIsler.SelectedItem is not IsKalemi seciliIs)
            {
                throw new GecersizIslemException("Lütfen listeden bir iş kalemi seçin.");
            }

            if (_cmbAtanacakCalisan.SelectedItem is not Calisan seciliCalisan)
            {
                throw new GecersizIslemException("Lütfen bir çalışan seçin.");
            }

            _proje.Ata(seciliIs.Id, seciliCalisan.Id);
            VeriDeposu.Kaydet(_proje, VeriDosyasi);
            ListeleriYenile();
        });
    }

    private void SeciliIsiTamamla()
    {
        IslemCalistir(() =>
        {
            if (_lstIsler.SelectedItem is not IsKalemi seciliIs)
            {
                throw new GecersizIslemException("Lütfen listeden bir iş kalemi seçin.");
            }

            _proje.Tamamla(seciliIs.Id);
            VeriDeposu.Kaydet(_proje, VeriDosyasi);
            ListeleriYenile();
        });
    }

    private void AramaYap()
    {
        IslemCalistir(() =>
        {
            var sonuclar = _proje.Ara(_txtArama.Text);
            _lstAramaSonuclari.Items.Clear();

            if (sonuclar.Count == 0)
            {
                _lstAramaSonuclari.Items.Add("Eşleşen kayıt bulunamadı.");
                return;
            }

            foreach (var kayit in sonuclar)
            {
                _lstAramaSonuclari.Items.Add(kayit);
            }
        });
    }

    private static void IslemCalistir(Action islem)
    {
        try
        {
            islem();
        }
        catch (GecersizIslemException ex)
        {
            MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Beklenmeyen bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
