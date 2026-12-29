using GorevTakipUygulamasi.Arayuzler;
using GorevTakipUygulamasi.Hatalar;
using GorevTakipUygulamasi.Modeller;
using GorevTakipUygulamasi.Servisler;

namespace GorevTakipUI;

public class AnaForm : Form
{
    private const string VeriDosyasi = "veriler.json";
    private readonly Proje _proje;

    private readonly ComboBox _cmbDurumFiltre = new ComboBox();
    private readonly ListBox _lstIsler = new ListBox();
    private readonly ComboBox _cmbTur = new ComboBox();
    private readonly TextBox _txtBaslik = new TextBox();
    private readonly TextBox _txtAciklama = new TextBox();
    private readonly Label _lblOncelik = new Label();
    private readonly ComboBox _cmbOncelik = new ComboBox();
    private readonly CheckBox _chkKritik = new CheckBox();
    private readonly Label _lblKonu = new Label();
    private readonly TextBox _txtKonu = new TextBox();
    private readonly ComboBox _cmbAtanacakCalisan = new ComboBox();

    private readonly ListBox _lstCalisanlar = new ListBox();
    private readonly TextBox _txtAdSoyad = new TextBox();
    private readonly TextBox _txtUnvan = new TextBox();

    private readonly TextBox _txtArama = new TextBox();
    private readonly ListBox _lstAramaSonuclari = new ListBox();

    private readonly ListBox _lstGecikenler = new ListBox();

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

        Proje proje = new Proje("Görev ve Proje Takip");
        OrnekVerileriYukle(proje);
        VeriDeposu.Kaydet(proje, VeriDosyasi);
        return proje;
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

    private void ArayuzuHazirla()
    {
        Text = _proje.Ad;
        Width = 980;
        Height = 620;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(880, 560);

        TabControl tabControl = new TabControl();
        tabControl.Dock = DockStyle.Fill;
        tabControl.TabPages.Add(IsKalemleriSekmesiOlustur());
        tabControl.TabPages.Add(CalisanlarSekmesiOlustur());
        tabControl.TabPages.Add(AramaSekmesiOlustur());
        tabControl.TabPages.Add(RaporSekmesiOlustur());

        Controls.Add(tabControl);
    }

    private TabPage IsKalemleriSekmesiOlustur()
    {
        TabPage sayfa = new TabPage("İş Kalemleri");
        sayfa.Padding = new Padding(12);

        Label lblFiltre = new Label();
        lblFiltre.Text = "Durum Filtresi:";
        lblFiltre.Location = new Point(12, 14);
        lblFiltre.AutoSize = true;

        _cmbDurumFiltre.Location = new Point(112, 10);
        _cmbDurumFiltre.Size = new Size(180, 25);
        _cmbDurumFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbDurumFiltre.Items.Add("Tümü");
        _cmbDurumFiltre.Items.Add("Yapılacak");
        _cmbDurumFiltre.Items.Add("Devam Ediyor");
        _cmbDurumFiltre.Items.Add("Tamamlandı");
        _cmbDurumFiltre.SelectedIndex = 0;
        _cmbDurumFiltre.SelectedIndexChanged += CmbDurumFiltre_SelectedIndexChanged;

        _lstIsler.Location = new Point(12, 42);
        _lstIsler.Size = new Size(915, 190);
        _lstIsler.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        GroupBox grpIslem = new GroupBox();
        grpIslem.Text = "Seçili İş Kalemi İşlemleri";
        grpIslem.Location = new Point(12, 242);
        grpIslem.Size = new Size(915, 65);
        grpIslem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        Label lblCalisanSec = new Label();
        lblCalisanSec.Text = "Çalışan:";
        lblCalisanSec.Location = new Point(12, 26);
        lblCalisanSec.AutoSize = true;

        _cmbAtanacakCalisan.Location = new Point(70, 22);
        _cmbAtanacakCalisan.Size = new Size(310, 25);
        _cmbAtanacakCalisan.DropDownStyle = ComboBoxStyle.DropDownList;

        Button btnAta = new Button();
        btnAta.Text = "Ata";
        btnAta.Location = new Point(395, 21);
        btnAta.Size = new Size(100, 28);
        btnAta.Click += BtnAta_Click;

        Button btnTamamla = new Button();
        btnTamamla.Text = "Tamamla";
        btnTamamla.Location = new Point(505, 21);
        btnTamamla.Size = new Size(120, 28);
        btnTamamla.Click += BtnTamamla_Click;

        grpIslem.Controls.Add(lblCalisanSec);
        grpIslem.Controls.Add(_cmbAtanacakCalisan);
        grpIslem.Controls.Add(btnAta);
        grpIslem.Controls.Add(btnTamamla);

        GroupBox grpEkle = new GroupBox();
        grpEkle.Text = "Yeni İş Kalemi Ekle";
        grpEkle.Location = new Point(12, 318);
        grpEkle.Size = new Size(915, 195);
        grpEkle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        Label lblTur = new Label();
        lblTur.Text = "Tür:";
        lblTur.Location = new Point(12, 28);
        lblTur.AutoSize = true;

        _cmbTur.Location = new Point(100, 24);
        _cmbTur.Size = new Size(180, 25);
        _cmbTur.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbTur.Items.Add("Görev");
        _cmbTur.Items.Add("Hata Kaydı");
        _cmbTur.Items.Add("Araştırma");
        _cmbTur.SelectedIndex = 0;
        _cmbTur.SelectedIndexChanged += CmbTur_SelectedIndexChanged;

        Label lblBaslik = new Label();
        lblBaslik.Text = "Başlık:";
        lblBaslik.Location = new Point(12, 64);
        lblBaslik.AutoSize = true;

        _txtBaslik.Location = new Point(100, 60);
        _txtBaslik.Size = new Size(340, 25);

        Label lblAciklama = new Label();
        lblAciklama.Text = "Açıklama:";
        lblAciklama.Location = new Point(12, 100);
        lblAciklama.AutoSize = true;

        _txtAciklama.Location = new Point(100, 96);
        _txtAciklama.Size = new Size(340, 52);
        _txtAciklama.Multiline = true;

        _lblOncelik.Text = "Öncelik:";
        _lblOncelik.Location = new Point(470, 28);
        _lblOncelik.AutoSize = true;

        _cmbOncelik.Location = new Point(545, 24);
        _cmbOncelik.Size = new Size(180, 25);
        _cmbOncelik.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbOncelik.Items.Add("1 - Düşük");
        _cmbOncelik.Items.Add("2 - Orta");
        _cmbOncelik.Items.Add("3 - Yüksek");
        _cmbOncelik.SelectedIndex = 1;

        _chkKritik.Text = "Kritik hata";
        _chkKritik.Location = new Point(470, 26);
        _chkKritik.AutoSize = true;

        _lblKonu.Text = "Konu:";
        _lblKonu.Location = new Point(470, 28);
        _lblKonu.AutoSize = true;

        _txtKonu.Location = new Point(545, 24);
        _txtKonu.Size = new Size(250, 25);

        Button btnIsEkle = new Button();
        btnIsEkle.Text = "İş Kalemi Ekle";
        btnIsEkle.Location = new Point(470, 96);
        btnIsEkle.Size = new Size(150, 34);
        btnIsEkle.Click += BtnIsEkle_Click;

        grpEkle.Controls.Add(lblTur);
        grpEkle.Controls.Add(_cmbTur);
        grpEkle.Controls.Add(lblBaslik);
        grpEkle.Controls.Add(_txtBaslik);
        grpEkle.Controls.Add(lblAciklama);
        grpEkle.Controls.Add(_txtAciklama);
        grpEkle.Controls.Add(_lblOncelik);
        grpEkle.Controls.Add(_cmbOncelik);
        grpEkle.Controls.Add(_chkKritik);
        grpEkle.Controls.Add(_lblKonu);
        grpEkle.Controls.Add(_txtKonu);
        grpEkle.Controls.Add(btnIsEkle);

        sayfa.Controls.Add(lblFiltre);
        sayfa.Controls.Add(_cmbDurumFiltre);
        sayfa.Controls.Add(_lstIsler);
        sayfa.Controls.Add(grpIslem);
        sayfa.Controls.Add(grpEkle);

        return sayfa;
    }

    private TabPage CalisanlarSekmesiOlustur()
    {
        TabPage sayfa = new TabPage("Çalışanlar");
        sayfa.Padding = new Padding(12);

        _lstCalisanlar.Location = new Point(12, 12);
        _lstCalisanlar.Size = new Size(915, 320);
        _lstCalisanlar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        GroupBox grpEkle = new GroupBox();
        grpEkle.Text = "Yeni Çalışan Ekle";
        grpEkle.Location = new Point(12, 346);
        grpEkle.Size = new Size(915, 110);
        grpEkle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        Label lblAdSoyad = new Label();
        lblAdSoyad.Text = "Ad Soyad:";
        lblAdSoyad.Location = new Point(12, 34);
        lblAdSoyad.AutoSize = true;

        _txtAdSoyad.Location = new Point(90, 30);
        _txtAdSoyad.Size = new Size(240, 25);

        Label lblUnvan = new Label();
        lblUnvan.Text = "Unvan:";
        lblUnvan.Location = new Point(360, 34);
        lblUnvan.AutoSize = true;

        _txtUnvan.Location = new Point(420, 30);
        _txtUnvan.Size = new Size(240, 25);

        Button btnEkle = new Button();
        btnEkle.Text = "Çalışan Ekle";
        btnEkle.Location = new Point(685, 28);
        btnEkle.Size = new Size(130, 30);
        btnEkle.Click += BtnCalisanEkle_Click;

        grpEkle.Controls.Add(lblAdSoyad);
        grpEkle.Controls.Add(_txtAdSoyad);
        grpEkle.Controls.Add(lblUnvan);
        grpEkle.Controls.Add(_txtUnvan);
        grpEkle.Controls.Add(btnEkle);

        sayfa.Controls.Add(_lstCalisanlar);
        sayfa.Controls.Add(grpEkle);

        return sayfa;
    }

    private TabPage AramaSekmesiOlustur()
    {
        TabPage sayfa = new TabPage("Arama");
        sayfa.Padding = new Padding(12);

        Label lblAra = new Label();
        lblAra.Text = "Aranacak metin:";
        lblAra.Location = new Point(12, 18);
        lblAra.AutoSize = true;

        _txtArama.Location = new Point(125, 14);
        _txtArama.Size = new Size(360, 25);

        Button btnAra = new Button();
        btnAra.Text = "Ara";
        btnAra.Location = new Point(500, 12);
        btnAra.Size = new Size(110, 28);
        btnAra.Click += BtnAra_Click;

        _lstAramaSonuclari.Location = new Point(12, 54);
        _lstAramaSonuclari.Size = new Size(915, 455);
        _lstAramaSonuclari.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        sayfa.Controls.Add(lblAra);
        sayfa.Controls.Add(_txtArama);
        sayfa.Controls.Add(btnAra);
        sayfa.Controls.Add(_lstAramaSonuclari);

        return sayfa;
    }

    private TabPage RaporSekmesiOlustur()
    {
        TabPage sayfa = new TabPage("Geciken İşler Raporu");
        sayfa.Padding = new Padding(12);

        Button btnYenile = new Button();
        btnYenile.Text = "Raporu Yenile";
        btnYenile.Location = new Point(12, 12);
        btnYenile.Size = new Size(130, 30);
        btnYenile.Click += BtnYenile_Click;

        _lstGecikenler.Location = new Point(12, 54);
        _lstGecikenler.Size = new Size(915, 455);
        _lstGecikenler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        sayfa.Controls.Add(btnYenile);
        sayfa.Controls.Add(_lstGecikenler);

        return sayfa;
    }

    private void CmbDurumFiltre_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ListeleriYenile();
    }

    private void CmbTur_SelectedIndexChanged(object? sender, EventArgs e)
    {
        TurAlanlariniGuncelle();
    }

    private void BtnYenile_Click(object? sender, EventArgs e)
    {
        ListeleriYenile();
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
            bool goster = false;

            if (filtreIndex == 0)
            {
                goster = true;
            }
            else if (filtreIndex == 1 && isKalemi.Durum == IsDurumu.Yapilacak)
            {
                goster = true;
            }
            else if (filtreIndex == 2 && isKalemi.Durum == IsDurumu.DevamEdiyor)
            {
                goster = true;
            }
            else if (filtreIndex == 3 && isKalemi.Durum == IsDurumu.Tamamlandi)
            {
                goster = true;
            }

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
        List<IsKalemi> gecikenler = _proje.GecikenleriGetir();

        foreach (IsKalemi geciken in gecikenler)
        {
            string atanan = "Atanmadı";
            if (geciken.AtananCalisan != null)
            {
                atanan = geciken.AtananCalisan.AdSoyad;
            }

            _lstGecikenler.Items.Add($"#{geciken.Id} | Tür: {geciken.TurAdi} | Başlık: {geciken.Baslik} | Son Tarih: {geciken.SonTarih:dd.MM.yyyy} | Atanan: {atanan}");
        }
    }

    private void BtnCalisanEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            Calisan calisan = new Calisan(_txtAdSoyad.Text, _txtUnvan.Text);
            _proje.CalisanEkle(calisan);
            VeriDeposu.Kaydet(_proje, VeriDosyasi);
            _txtAdSoyad.Clear();
            _txtUnvan.Clear();
            ListeleriYenile();
            MessageBox.Show($"Çalışan eklendi: {calisan.AdSoyad}", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

    private void BtnIsEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            IsKalemi yeniIs;

            if (_cmbTur.SelectedIndex == 0)
            {
                int oncelik = _cmbOncelik.SelectedIndex + 1;
                yeniIs = new Gorev(_txtBaslik.Text, _txtAciklama.Text, oncelik);
            }
            else if (_cmbTur.SelectedIndex == 1)
            {
                yeniIs = new HataKaydi(_txtBaslik.Text, _txtAciklama.Text, _chkKritik.Checked);
            }
            else
            {
                yeniIs = new Arastirma(_txtBaslik.Text, _txtAciklama.Text, _txtKonu.Text);
            }

            _proje.IsKalemiEkle(yeniIs);
            VeriDeposu.Kaydet(_proje, VeriDosyasi);
            _txtBaslik.Clear();
            _txtAciklama.Clear();
            _txtKonu.Clear();
            _chkKritik.Checked = false;
            ListeleriYenile();
            MessageBox.Show($"İş kalemi eklendi: {yeniIs.Baslik}", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

    private void BtnAta_Click(object? sender, EventArgs e)
    {
        try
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

    private void BtnTamamla_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_lstIsler.SelectedItem is not IsKalemi seciliIs)
            {
                throw new GecersizIslemException("Lütfen listeden bir iş kalemi seçin.");
            }

            _proje.Tamamla(seciliIs.Id);
            VeriDeposu.Kaydet(_proje, VeriDosyasi);
            ListeleriYenile();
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

    private void BtnAra_Click(object? sender, EventArgs e)
    {
        try
        {
            List<IAranabilir> sonuclar = _proje.Ara(_txtArama.Text);
            _lstAramaSonuclari.Items.Clear();

            if (sonuclar.Count == 0)
            {
                _lstAramaSonuclari.Items.Add("Eşleşen kayıt bulunamadı.");
                return;
            }

            foreach (IAranabilir kayit in sonuclar)
            {
                _lstAramaSonuclari.Items.Add(kayit);
            }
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
