using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.XtraBars.Alerter;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;
using GunlukRutinOtomasyonu.Models;
using GunlukRutinOtomasyonu.Repositories;
using GunlukRutinOtomasyonu.Services;

namespace GunlukRutinOtomasyonu
{
    public partial class Form1 : XtraForm
    {
        private readonly AliskanlikRepository _repository;
        private readonly GeminiAiService _aiService;
        private List<Aliskanlik> _mevcutListe;

        // RutinPro Renk Paleti (HTML tasarımından birebir)
        // RutinPro Modern Pastel Renk Paleti
        // RutinPro Yılbaşı Konsepti - Modern Pastel Çam Yeşili & Krem Palet
        private readonly Color _bgSurface = Color.FromArgb(244, 247, 246);      // Açık kar beyazı/yeşil ana zemin
        private readonly Color _bgSidebar = Color.FromArgb(236, 241, 239);      // Sol menü yumuşak gri-yeşil
        private readonly Color _bgCard = Color.White;                           // Form ve tablo kartları (#FFFFFF)
        private readonly Color _borderColor = Color.FromArgb(215, 224, 220);    // İnce pastel çam-gri kenarlık
        private readonly Color _primaryColor = Color.FromArgb(14, 71, 56);      // Koyu çam yeşili ana vurgu
        private readonly Color _successColor = Color.FromArgb(15, 118, 86);     // Canlı çam yeşili
        private readonly Color _warningColor = Color.FromArgb(180, 95, 6);      // Sıcak altın/kehribar
        private readonly Color _secondaryColor = Color.FromArgb(155, 28, 28);   // Yılbaşı bordosu/kırmızısı
        private readonly Color _textDark = Color.FromArgb(20, 38, 32);          // Koyu çam-siyah yazı
        private readonly Color _textMuted = Color.FromArgb(95, 115, 108);       // İkincil gri-yeşil yazı
        // Sayfa Panelleri (Sidebar ile geçiş)
        private PanelControl _pnlGunluk;
        private PanelControl _pnlIstatistik;
        private PanelControl _pnlAiKoc;
        private SimpleButton _btnNavGunluk, _btnNavIstatistik, _btnNavAi;
        private class UcusanOge
        {
            public float X, Y, HizY, HizX, Boyut;
            public string Sembol;
            public Color Renk;
        }

        private List<UcusanOge> _ucusanlar = new List<UcusanOge>();
        private Timer _animasyonTimer;
        private Random _rnd = new Random();
        // KPI Kart Değerleri
        private LabelControl _lblToplamVal, _lblTamamlananVal, _lblBekleyenVal, _lblYuzdeVal, _lblProgressCaption;
        private ProgressBarControl _progressBar;

        // Kontroller
        private SearchControl _searchControl;
        private ComboBoxEdit _cmbFiltre;
        private ChartControl _chartKategori, _chartTamamlanma;
        private AlertControl _alertControl;
        private TextEdit _txtAiSoru;
        private SimpleButton _btnAiSoruSor;
        private Timer _hatirlaticiTimer;
        private HashSet<int> _bildirilenIdler = new HashSet<int>();

        public Form1()
        {
            InitializeComponent();
            _repository = new AliskanlikRepository();
            _aiService = new GeminiAiService();
            _mevcutListe = new List<Aliskanlik>();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (cmbKategori.Properties.Items.Count == 0)
                cmbKategori.Properties.Items.AddRange(new string[] { "Ders / İş", "Spor", "Kişisel Gelişim", "Sağlık" });
            cmbKategori.SelectedIndex = 0;

            RutinProArayuzuKur();
            HatirlaticiTimerBaslat();
            AliskanliklariListele();
            CicekliAnimasyonuBaslat();
        }

        private void RutinProArayuzuKur()
        {
            this.Text = "Günlük Panel — RutinPro";
            this.Size = new Size(1280, 780);
            this.MinimumSize = new Size(1180, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = _bgSurface;

            // --- SOL SIDEBAR ---
            PanelControl sidebar = new PanelControl
            {
                Dock = DockStyle.Left,
                Width = 240,
                BorderStyle = BorderStyles.NoBorder,
                Appearance = { BackColor = _bgSidebar, Options = { UseBackColor = true } }
            };
            // Sağ ince çizgi
            Panel borderRight = new Panel { Dock = DockStyle.Right, Width = 1, BackColor = _borderColor };
            sidebar.Controls.Add(borderRight);

            // Marka Başlığı (RutinPro)
            PanelControl brandIcon = new PanelControl
            {
                Location = new Point(20, 22),
                Size = new Size(38, 38),
                BorderStyle = BorderStyles.NoBorder,
                Appearance = { BackColor = _primaryColor, Options = { UseBackColor = true } }
            };
            LabelControl lblIcon = new LabelControl
            {
                Text = "✓",
                Dock = DockStyle.Fill,
                Appearance = { Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = Color.White, TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Center, VAlignment = DevExpress.Utils.VertAlignment.Center }, Options = { UseFont = true, UseForeColor = true, UseTextOptions = true } }
            };
            brandIcon.Controls.Add(lblIcon);

            LabelControl lblBrand = new LabelControl
            {
                Text = "RutinPro",
                Location = new Point(68, 22),
                Appearance = { Font = new Font("Segoe UI", 12.5f, FontStyle.Bold), ForeColor = _textDark, Options = { UseFont = true, UseForeColor = true } }
            };
            LabelControl lblSubBrand = new LabelControl
            {
                Text = "Alışkanlık Takibi",
                Location = new Point(68, 43),
                Appearance = { Font = new Font("Segoe UI", 8.5f), ForeColor = _textMuted, Options = { UseFont = true, UseForeColor = true } }
            };
            sidebar.Controls.AddRange(new Control[] { brandIcon, lblBrand, lblSubBrand });

            // Navigasyon Butonları
            _btnNavGunluk = NavButonOlustur("Günlük Panel", 92, true);
            _btnNavIstatistik = NavButonOlustur("İstatistikler && Grafikler", 138, false);
            _btnNavAi = NavButonOlustur("AI Koç Sohbet", 184, false);

            _btnNavGunluk.Click += (s, e) => SayfaDegistir(0);
            _btnNavIstatistik.Click += (s, e) => SayfaDegistir(1);
            _btnNavAi.Click += (s, e) => SayfaDegistir(2);

            sidebar.Controls.AddRange(new Control[] { _btnNavGunluk, _btnNavIstatistik, _btnNavAi });
            sidebar.Controls.AddRange(new Control[] { _btnNavGunluk, _btnNavIstatistik, _btnNavAi });
          

            // Alt Rapor & Yedekleme Menüsü
            Panel lineUtil = new Panel { Location = new Point(16, 515), Size = new Size(206, 1), BackColor = _borderColor };
            LabelControl lblUtil = new LabelControl
            {
                Text = "RAPOR && YEDEKLEME",
                Location = new Point(20, 526),
                Appearance = { Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), ForeColor = _textMuted, Options = { UseFont = true, UseForeColor = true } }
            };
            SimpleButton btnPdf = UtilButonOlustur("PDF Rapor", 550, Color.FromArgb(186, 26, 26));
            SimpleButton btnExcel = UtilButonOlustur("Excel Rapor", 588, _successColor);
            SimpleButton btnYedekAl = UtilButonOlustur("Yedek Al (CSV)", 626, _secondaryColor);
            SimpleButton btnYedekYukle = UtilButonOlustur("Yedek Yükle", 664, _primaryColor);

            btnPdf.Click += BtnPdf_Click;
            btnExcel.Click += BtnExcel_Click;
            btnYedekAl.Click += BtnYedekAl_Click;
            btnYedekYukle.Click += BtnYedekYukle_Click;

            sidebar.Controls.AddRange(new Control[] { lineUtil, lblUtil, btnPdf, btnExcel, btnYedekAl, btnYedekYukle });
            this.Controls.Add(sidebar);

            // --- ANA ÇALIŞMA ALANI ---
            PanelControl mainArea = new PanelControl
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyles.NoBorder,
                Appearance = { BackColor = _bgSurface, Options = { UseBackColor = true } }
            };
            this.Controls.Add(mainArea);
            mainArea.BringToFront();

            // 1. SAYFA: GÜNLÜK PANEL
            _pnlGunluk = new PanelControl { Dock = DockStyle.Fill, BorderStyle = BorderStyles.NoBorder, Appearance = { BackColor = _bgSurface, Options = { UseBackColor = true } } };
            _pnlGunluk.Appearance.Image = Properties.Resources.olAFFF;
            _pnlGunluk.Appearance.Options.UseImage = true;
            _pnlGunluk.ContentImageAlignment = ContentAlignment.MiddleCenter;
            mainArea.Controls.Add(_pnlGunluk);

            // Başlık
            // Başlık
            LabelControl lblTitle = new LabelControl
            {
                Text = "Günlük Panel",
                Location = new Point(32, 24),
                Appearance = { Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = _textDark, Options = { UseFont = true, UseForeColor = true } }
            };

            LabelControl lblYilbasiRozet = new LabelControl
            {
                Text = " ❄ Yeni Yıl Özel • 2027 ",
                Location = new Point(210, 30),
                AutoSizeMode = LabelAutoSizeMode.Default,
                Appearance =
    {
        Font = new Font("Segoe UI", 9f, FontStyle.Bold),
        BackColor = Color.FromArgb(254, 243, 199), // Yumuşak altın/krem arka plan
        ForeColor = Color.FromArgb(146, 64, 14),   // Koyu kehribar yazı
        Options = { UseFont = true, UseBackColor = true, UseForeColor = true }
    }
            };

            LabelControl lblDate = new LabelControl
            {
                Text = DateTime.Now.ToString("dd MMMM yyyy, dddd") + " — Kar yağarken bugünkü hedeflerini takip et, yılbaşı serini koru.",
                Location = new Point(34, 60),
                Appearance = { Font = new Font("Segoe UI", 9.5f), ForeColor = _textMuted, Options = { UseFont = true, UseForeColor = true } }
            };
            _pnlGunluk.Controls.AddRange(new Control[] { lblTitle, lblYilbasiRozet, lblDate });

            // 4'lü KPI Özet Kartları
            // 4'lü KPI Özet Kartları
            _lblToplamVal = KpiKartEkle(_pnlGunluk, 32, 98, 225, "Toplam Rutin", "0", "Aktif günlük alışkanlık", _textDark, Color.FromArgb(224, 219, 255));          // Lavanta
            _lblTamamlananVal = KpiKartEkle(_pnlGunluk, 273, 98, 225, "Tamamlanan", "0", "Bugün işaretlenenler", _successColor, Color.FromArgb(209, 250, 229));     // Nane Yeşili
            _lblBekleyenVal = KpiKartEkle(_pnlGunluk, 514, 98, 225, "Bekleyen", "0", "Gün sonuna kadar kalan", _warningColor, Color.FromArgb(255, 237, 213));         // Şeftali

            // 4. Kart: İlerleme Çubuğu Kartı
            PanelControl cardProg = KartOlustur(755, 98, 235, 135, Color.FromArgb(204, 251, 241));                                                                    // Turkuaz
            LabelControl lblProgTitle = new LabelControl { Text = "Günlük İlerleme", Location = new Point(16, 14), Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = _textMuted, Options = { UseFont = true, UseForeColor = true } } };
            _lblYuzdeVal = new LabelControl { Text = "%0", Location = new Point(178, 12), Appearance = { Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = _primaryColor, Options = { UseFont = true, UseForeColor = true } } };
            _progressBar = new ProgressBarControl
            {
                Location = new Point(16, 48),
                Size = new Size(203, 18),
                Properties = { ShowTitle = false, PercentView = true, StartColor = _successColor, EndColor = Color.FromArgb(34, 197, 94) }
            };
            _lblProgressCaption = new LabelControl { Text = "0 / 0 rutin tamamlandı", Location = new Point(16, 78), Appearance = { Font = new Font("Segoe UI", 8.5f), ForeColor = _textMuted, Options = { UseFont = true, UseForeColor = true } } };
            cardProg.Controls.AddRange(new Control[] { lblProgTitle, _lblYuzdeVal, _progressBar, _lblProgressCaption });
            _pnlGunluk.Controls.Add(cardProg);

            // Hızlı Ekleme Kartı
            PanelControl cardAdd = KartOlustur(32, 228, 958, 86);
            LabelControl l1 = new LabelControl { Text = "Alışkanlık Adı", Location = new Point(18, 14), Appearance = { Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = _textDark, Options = { UseFont = true, UseForeColor = true } } };
            LabelControl l2 = new LabelControl { Text = "Kategori", Location = new Point(400, 14), Appearance = { Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = _textDark, Options = { UseFont = true, UseForeColor = true } } };
            LabelControl l3 = new LabelControl { Text = "Hedef Saat", Location = new Point(620, 14), Appearance = { Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = _textDark, Options = { UseFont = true, UseForeColor = true } } };

            textBaslik.Parent = cardAdd; textBaslik.Location = new Point(18, 36); textBaslik.Size = new Size(368, 32); textBaslik.Font = new Font("Segoe UI", 9.5f);
            cmbKategori.Parent = cardAdd; cmbKategori.Location = new Point(400, 36); cmbKategori.Size = new Size(206, 32); cmbKategori.Font = new Font("Segoe UI", 9.5f);
            timeHedef.Parent = cardAdd; timeHedef.Location = new Point(620, 36); timeHedef.Size = new Size(140, 32); timeHedef.Font = new Font("Segoe UI", 9.5f);
            btnEkle.Parent = cardAdd; btnEkle.Text = "+ Ekle"; btnEkle.Location = new Point(1010, 34); btnEkle.Size = new Size(166, 36);
            ButonStilVer(btnEkle, _primaryColor, Color.White);

            cardAdd.Controls.AddRange(new Control[] { l1, l2, l3 });
            _pnlGunluk.Controls.Add(cardAdd);

            // Tablo Kartı
            PanelControl cardTable = KartOlustur(32, 330, 1194, 390);
            LabelControl lblTabloBaslik = new LabelControl { Text = "Bugünkü Rutinler", Location = new Point(18, 18), Appearance = { Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = _textDark, Options = { UseFont = true, UseForeColor = true } } };

            _cmbFiltre = new ComboBoxEdit { Location = new Point(766, 16), Size = new Size(165, 30), Font = new Font("Segoe UI", 9.5f) };
            _cmbFiltre.Properties.Items.AddRange(new string[] { "Tümü", "Bekleyenler", "Tamamlananlar", "Ders / İş", "Spor", "Kişisel Gelişim", "Sağlık" });
            _cmbFiltre.SelectedIndex = 0;
            _cmbFiltre.SelectedIndexChanged += (s, e) => FiltreleVeListele();

            _searchControl = new SearchControl { Location = new Point(944, 16), Size = new Size(232, 30), Client = gridAliskanliklar, Properties = { NullValuePrompt = "Alışkanlık ara..." } };

            gridAliskanliklar.Parent = cardTable;
            gridAliskanliklar.Location = new Point(18, 58);
            gridAliskanliklar.Size = new Size(1158, 268);

            // Tablo Altı Aksiyon Butonları
            btnTamamla.Parent = cardTable; btnTamamla.Text = "✓ Tamamlandı İşaretle"; btnTamamla.Location = new Point(18, 338); btnTamamla.Size = new Size(195, 36);
            btnGuncelle.Parent = cardTable; btnGuncelle.Text = "Güncelle"; btnGuncelle.Location = new Point(225, 338); btnGuncelle.Size = new Size(130, 36);
            btnSil.Parent = cardTable; btnSil.Text = "Sil"; btnSil.Location = new Point(367, 338); btnSil.Size = new Size(110, 36);

            ButonStilVer(btnTamamla, _primaryColor, Color.White);                        // Koyu çam yeşili
            ButonStilVer(btnGuncelle, Color.FromArgb(25, 95, 76), Color.White);          // Orta çam yeşili
            ButonStilVer(btnSil, _secondaryColor, Color.White);                          // Yılbaşı bordosu

            cardTable.Controls.AddRange(new Control[] { lblTabloBaslik, _cmbFiltre, _searchControl });
            _pnlGunluk.Controls.Add(cardTable);

            // 2. SAYFA: İSTATİSTİKLER & GRAFİKLER
            _pnlIstatistik = new PanelControl { Dock = DockStyle.Fill, Visible = false, BorderStyle = BorderStyles.NoBorder, Appearance = { BackColor = _bgSurface, Options = { UseBackColor = true } } };
            LabelControl lblIstTitle = new LabelControl { Text = "İstatistikler & Grafikler", Location = new Point(32, 24), Appearance = { Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = _textDark, Options = { UseFont = true, UseForeColor = true } } };
            _chartKategori = new ChartControl { Location = new Point(32, 84), Size = new Size(468, 610) };
            _chartKategori.Titles.Add(new ChartTitle { Text = "Kategorilere Göre Dağılım", Font = new Font("Segoe UI", 11f, FontStyle.Bold) });
            _chartTamamlanma = new ChartControl { Location = new Point(522, 84), Size = new Size(468, 610) };
            _chartTamamlanma.Titles.Add(new ChartTitle { Text = "Tamamlanan vs Bekleyen", Font = new Font("Segoe UI", 11f, FontStyle.Bold) });
            _pnlIstatistik.Controls.AddRange(new Control[] { lblIstTitle, _chartKategori, _chartTamamlanma });
            mainArea.Controls.Add(_pnlIstatistik);

            // 3. SAYFA: AI KOÇ SOHBET
            _pnlAiKoc = new PanelControl { Dock = DockStyle.Fill, Visible = false, BorderStyle = BorderStyles.NoBorder, Appearance = { BackColor = _bgSurface, Options = { UseBackColor = true } } };
            LabelControl lblAiTitle = new LabelControl { Text = "AI Koç & Rutin Analizi", Location = new Point(32, 24), Appearance = { Font = new Font("Segoe UI", 18f, FontStyle.Bold), ForeColor = _textDark, Options = { UseFont = true, UseForeColor = true } } };
            btnAiOneri.Parent = _pnlAiKoc; btnAiOneri.Text = "Genel Günlük Rutin Analizi Al"; btnAiOneri.Location = new Point(32, 84); btnAiOneri.Size = new Size(958, 44);
            ButonStilVer(btnAiOneri, _primaryColor, Color.White);

            memoAiSonuc.Parent = _pnlAiKoc; memoAiSonuc.Location = new Point(32, 142); memoAiSonuc.Size = new Size(958, 490);
            memoAiSonuc.Properties.ReadOnly = true; memoAiSonuc.Font = new Font("Segoe UI", 10.5f);

            _txtAiSoru = new TextEdit { Location = new Point(32, 650), Size = new Size(760, 40), Font = new Font("Segoe UI", 10f), Properties = { NullValuePrompt = "AI Koça özel bir soru sor..." } };
            _btnAiSoruSor = new SimpleButton { Text = "Soruyu Gönder", Location = new Point(808, 648), Size = new Size(182, 42) };
            ButonStilVer(_btnAiSoruSor, _primaryColor, Color.White);
            _btnAiSoruSor.Click += BtnAiSoruSor_Click;
            _pnlAiKoc.Controls.AddRange(new Control[] { lblAiTitle, _txtAiSoru, _btnAiSoruSor });
            mainArea.Controls.Add(_pnlAiKoc);

            // Grid Görünümü
            // Grid Görünümü
            gridView1.OptionsView.ShowGroupPanel = false;
            gridView1.OptionsView.ShowIndicator = false;              // Soldaki ok sütununu gizle
            gridView1.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
            gridView1.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.True;
            gridView1.RowHeight = 38;
            gridView1.ColumnPanelRowHeight = 36;
            gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;

            // Başlık görünümü
            gridView1.Appearance.HeaderPanel.BackColor = Color.FromArgb(241, 245, 249);
            gridView1.Appearance.HeaderPanel.ForeColor = _textMuted;
            gridView1.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            gridView1.Appearance.HeaderPanel.Options.UseBackColor = true;
            gridView1.Appearance.HeaderPanel.Options.UseForeColor = true;
            gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            gridView1.Appearance.Row.Font = new Font("Segoe UI", 9.5f);

            // Seçili satırın turkuaz vurgusu
            Color seciliTurkuaz = Color.FromArgb(230, 240, 235); // Yumuşak çam yeşili (#E6F0EB)
            gridView1.Appearance.FocusedRow.BackColor = seciliTurkuaz;
            gridView1.Appearance.FocusedRow.ForeColor = _textDark;
            gridView1.Appearance.FocusedRow.Options.UseBackColor = true;
            gridView1.Appearance.FocusedRow.Options.UseForeColor = true;

            gridView1.Appearance.SelectedRow.BackColor = seciliTurkuaz;
            gridView1.Appearance.SelectedRow.ForeColor = _textDark;
            gridView1.Appearance.SelectedRow.Options.UseBackColor = true;
            gridView1.Appearance.SelectedRow.Options.UseForeColor = true;
            gridView1.RowStyle -= gridView1_RowStyle;
            gridView1.RowStyle += gridView1_RowStyle;
            gridView1.FocusedRowChanged -= gridView1_FocusedRowChanged;
            gridView1.FocusedRowChanged += gridView1_FocusedRowChanged;

            _alertControl = new AlertControl();
        }

        private PanelControl KartOlustur(int x, int y, int w, int h, Color? ozelArkaPlan = null)
        {
            Color bg = ozelArkaPlan ?? _bgCard;
            PanelControl pnl = new PanelControl
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                BorderStyle = BorderStyles.Simple,
                BackColor = bg,
                Appearance =
        {
            BackColor = bg,
            BorderColor = _borderColor,
            Options = { UseBackColor = true, UseBorderColor = true }
        }
            };

            pnl.LookAndFeel.UseDefaultLookAndFeel = false;
            pnl.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            pnl.BackColor = bg;

            return pnl;
        }

        private LabelControl KpiKartEkle(PanelControl parent, int x, int y, int w, string baslik, string deger, string altYazi, Color degerRengi, Color? kartRengi = null)
        {
            PanelControl card = KartOlustur(x, y, w, 135, kartRengi);
            LabelControl lTitle = new LabelControl
            {
                Text = baslik,
                Location = new Point(16, 14),
                Appearance = { Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = _textDark, Options = { UseFont = true, UseForeColor = true } }
            };
            LabelControl lVal = new LabelControl
            {
                Text = deger,
                Location = new Point(16, 44),
                Appearance = { Font = new Font("Segoe UI", 22f, FontStyle.Bold), ForeColor = degerRengi, Options = { UseFont = true, UseForeColor = true } }
            };
            LabelControl lSub = new LabelControl
            {
                Text = altYazi,
                Location = new Point(16, 94),
                Appearance = { Font = new Font("Segoe UI", 8.5f), ForeColor = _textMuted, Options = { UseFont = true, UseForeColor = true } }
            };

            card.Controls.AddRange(new Control[] { lTitle, lVal, lSub });
            parent.Controls.Add(card);
            return lVal;
        }

        private SimpleButton NavButonOlustur(string yazi, int y, bool aktif)
        {
            SimpleButton btn = new SimpleButton
            {
                Text = "  " + yazi,
                Location = new Point(16, y),
                Size = new Size(206, 38),
                Appearance = { TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Near }, Options = { UseTextOptions = true } }
            };
            ButonStilVer(btn, aktif ? _primaryColor : _bgSidebar, aktif ? Color.White : _textMuted);
            return btn;
        }

        private SimpleButton UtilButonOlustur(string yazi, int y, Color yaziRengi)
        {
            SimpleButton btn = new SimpleButton
            {
                Text = "  " + yazi,
                Location = new Point(16, y),
                Size = new Size(206, 32),
                Appearance = { TextOptions = { HAlignment = DevExpress.Utils.HorzAlignment.Near }, Options = { UseTextOptions = true } }
            };
            ButonStilVer(btn, _bgSidebar, yaziRengi);
            return btn;
        }

        private void SayfaDegistir(int index)
        {
            _pnlGunluk.Visible = (index == 0);
            _pnlIstatistik.Visible = (index == 1);
            _pnlAiKoc.Visible = (index == 2);

            ButonStilVer(_btnNavGunluk, index == 0 ? _primaryColor : _bgSidebar, index == 0 ? Color.White : _textMuted);
            ButonStilVer(_btnNavIstatistik, index == 1 ? _primaryColor : _bgSidebar, index == 1 ? Color.White : _textMuted);
            ButonStilVer(_btnNavAi, index == 2 ? _primaryColor : _bgSidebar, index == 2 ? Color.White : _textMuted);
        }

        private void ButonStilVer(SimpleButton btn, Color arkaPlan, Color yaziRengi)
        {
            btn.LookAndFeel.UseDefaultLookAndFeel = false;
            btn.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btn.Appearance.BackColor = arkaPlan;
            btn.Appearance.ForeColor = yaziRengi;
            btn.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
        }

        private void HatirlaticiTimerBaslat()
        {
            _hatirlaticiTimer = new Timer { Interval = 60000 };
            _hatirlaticiTimer.Tick += (s, e) =>
            {
                var simdi = DateTime.Now.TimeOfDay;
                foreach (var a in _mevcutListe)
                {
                    if (!a.BugunTamamlandiMi && !_bildirilenIdler.Contains(a.Id) && Math.Abs((simdi - a.HedefSaat).TotalMinutes) <= 2)
                    {
                        _bildirilenIdler.Add(a.Id);
                        _alertControl.Show(this, "Alışkanlık Zamanı!", $"'{a.Baslik}' için hedef saat ({a.HedefSaat:hh\\:mm}) geldi!");
                    }
                }
            };
            _hatirlaticiTimer.Start();
        }

        private void AliskanliklariListele()
        {
            try
            {
                _mevcutListe = _repository.TumunuGetir();
                foreach (var a in _mevcutListe)
                {
                    if (a.Seri == 0 && a.BugunTamamlandiMi) a.Seri = 1;
                }
                FiltreleVeListele();
                OzetVeGrafikleriGuncelle();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltreleVeListele()
        {
            string seciliFiltre = _cmbFiltre?.Text ?? "Tümü";
            IEnumerable<Aliskanlik> kaynak = _mevcutListe;

            if (seciliFiltre == "Bekleyenler") kaynak = _mevcutListe.Where(a => !a.BugunTamamlandiMi);
            else if (seciliFiltre == "Tamamlananlar") kaynak = _mevcutListe.Where(a => a.BugunTamamlandiMi);
            else if (seciliFiltre != "Tümü") kaynak = _mevcutListe.Where(a => a.Kategori == seciliFiltre);

            gridAliskanliklar.DataSource = null;
            gridAliskanliklar.DataSource = kaynak.ToList();

            if (gridView1.Columns["AktifMi"] != null) gridView1.Columns["AktifMi"].Visible = false;
            if (gridView1.Columns["OlusturmaTarihi"] != null) gridView1.Columns["OlusturmaTarihi"].Visible = false;
            if (gridView1.Columns["Baslik"] != null) gridView1.Columns["Baslik"].Caption = "Alışkanlık Adı";
            if (gridView1.Columns["HedefSaat"] != null) gridView1.Columns["HedefSaat"].Caption = "Hedef Saat";
            if (gridView1.Columns["BugunTamamlandiMi"] != null) gridView1.Columns["BugunTamamlandiMi"].Caption = "Durum";
            if (gridView1.Columns["Seri"] != null) gridView1.Columns["Seri"].Caption = "Seri (Gün)";

            gridView1.BestFitColumns();
        }

        private void OzetVeGrafikleriGuncelle()
        {
            int toplam = _mevcutListe.Count;
            int tamamlanan = _mevcutListe.Count(a => a.BugunTamamlandiMi);
            int bekleyen = toplam - tamamlanan;
            int yuzde = toplam > 0 ? (int)Math.Round((double)tamamlanan / toplam * 100) : 0;

            _lblToplamVal.Text = toplam.ToString();
            _lblTamamlananVal.Text = tamamlanan.ToString();
            _lblBekleyenVal.Text = bekleyen.ToString();
            _lblYuzdeVal.Text = "%" + yuzde;
            _progressBar.Position = yuzde;
            _lblProgressCaption.Text = $"{tamamlanan} / {toplam} rutin tamamlandı";

            if (_chartKategori != null)
            {
                _chartKategori.Series.Clear();
                Series seri = new Series("Kategoriler", ViewType.Pie);
                foreach (var g in _mevcutListe.GroupBy(a => a.Kategori))
                    seri.Points.Add(new SeriesPoint(g.Key, g.Count()));
                seri.Label.TextPattern = "{A}: {V}";
                _chartKategori.Series.Add(seri);
                _chartKategori.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
            }

            if (_chartTamamlanma != null)
            {
                _chartTamamlanma.Series.Clear();
                Series barSeri = new Series("Durum", ViewType.Bar);
                barSeri.Points.Add(new SeriesPoint("Tamamlanan", tamamlanan));
                barSeri.Points.Add(new SeriesPoint("Bekleyen", bekleyen));
                barSeri.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
                _chartTamamlanma.Series.Add(barSeri);
            }
        }

        private void BtnPdf_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "PDF Dosyası|*.pdf", FileName = "AliskanlikRaporu.pdf" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    gridView1.ExportToPdf(sfd.FileName);
                    XtraMessageBox.Show("PDF raporu kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnExcel_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Dosyası|*.xlsx", FileName = "AliskanlikRaporu.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    gridView1.ExportToXlsx(sfd.FileName);
                    XtraMessageBox.Show("Excel raporu kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnYedekAl_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV Yedek|*.csv", FileName = "RutinYedek.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("Baslik;Kategori;HedefSaat");
                    foreach (var a in _mevcutListe)
                        sb.AppendLine($"{a.Baslik};{a.Kategori};{a.HedefSaat:hh\\:mm}");
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    XtraMessageBox.Show("Yedek dosyası oluşturuldu!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnYedekYukle_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "CSV Yedek|*.csv" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    var satirlar = File.ReadAllLines(ofd.FileName, Encoding.UTF8).Skip(1);
                    int eklenen = 0;
                    foreach (var s in satirlar)
                    {
                        var parca = s.Split(';');
                        if (parca.Length >= 3 && TimeSpan.TryParse(parca[2], out TimeSpan saat))
                        {
                            _repository.Ekle(new Aliskanlik { Baslik = parca[0], Kategori = parca[1], HedefSaat = saat });
                            eklenen++;
                        }
                    }
                    AliskanliklariListele();
                    XtraMessageBox.Show($"{eklenen} alışkanlık yedekten başarıyla yüklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void gridView1_RowStyle(object sender, DevExpress.XtraGrid.Views.Grid.RowStyleEventArgs e)
        {
            if (e.RowHandle >= 0)
            {
                var tamamlandi = gridView1.GetRowCellValue(e.RowHandle, "BugunTamamlandiMi");
                if (tamamlandi != null && Convert.ToBoolean(tamamlandi))
                {
                    e.Appearance.BackColor = Color.FromArgb(220, 252, 231); // #DCFCE7
                    e.Appearance.ForeColor = Color.FromArgb(20, 83, 45);    // #14532D
                }
            }
        }

        private void gridView1_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            if (gridView1.GetFocusedRow() is Aliskanlik secili)
            {
                textBaslik.Text = secili.Baslik;
                cmbKategori.Text = secili.Kategori;
                timeHedef.Time = DateTime.Today.Add(secili.HedefSaat);
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                _repository.Ekle(new Aliskanlik { Baslik = textBaslik.Text, Kategori = cmbKategori.Text, HedefSaat = timeHedef.Time.TimeOfDay });
                textBaslik.Text = "";
                AliskanliklariListele();
                XtraMessageBox.Show("Yeni alışkanlık eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { XtraMessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!(gridView1.GetFocusedRow() is Aliskanlik secili)) return;
            try
            {
                secili.Baslik = textBaslik.Text;
                secili.Kategori = cmbKategori.Text;
                secili.HedefSaat = timeHedef.Time.TimeOfDay;
                _repository.Guncelle(secili);
                AliskanliklariListele();
                XtraMessageBox.Show("Alışkanlık güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!(gridView1.GetFocusedRow() is Aliskanlik secili)) return;
            if (XtraMessageBox.Show($"'{secili.Baslik}' silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _repository.Sil(secili.Id);
                textBaslik.Text = "";
                AliskanliklariListele();
            }
        }

        private void btnTamamla_Click(object sender, EventArgs e)
        {
            if (!(gridView1.GetFocusedRow() is Aliskanlik secili)) return;
            _repository.BugunTamamlandiIsaretle(secili.Id);
            AliskanliklariListele();
            XtraMessageBox.Show($"Tebrikler! '{secili.Baslik}' tamamlandı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void btnAiOneri_Click(object sender, EventArgs e)
        {
            btnAiOneri.Enabled = false;
            memoAiSonuc.Text = "Yapay zeka rutinlerini analiz ediyor...";
            try { memoAiSonuc.Text = await _aiService.GunlukAnalizVeOneriGetirAsync(_mevcutListe); }
            catch (Exception ex) { memoAiSonuc.Text = "Hata: " + ex.Message; }
            finally { btnAiOneri.Enabled = true; }
        }

        private async void BtnAiSoruSor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtAiSoru.Text)) return;
            string soru = _txtAiSoru.Text.Trim();
            _btnAiSoruSor.Enabled = false;
            memoAiSonuc.Text = $"Sen: {soru}\r\n\r\nAI Koç düşünüyor...";
            try
            {
                string yanit = await _aiService.OzelSoruSorAsync(soru, _mevcutListe);
                memoAiSonuc.Text = $"Sen: {soru}\r\n\r\nAI Koç:\r\n{yanit}";
                _txtAiSoru.Text = "";
            }
            catch (Exception ex) { memoAiSonuc.Text = "Hata: " + ex.Message; }
            finally { _btnAiSoruSor.Enabled = true; }
        }

        private void CicekliAnimasyonuBaslat()
        {
            MotivasyonKartiEkle();
            string[] semboller = { "❀", "✿", "🦋", "✨", "❁", "🌸", "🌼" };
            Color[] renkler =
            {
        Color.FromArgb(255, 130, 171), // Pastel pembe
        Color.FromArgb(255, 193, 7),   // Güneş sarısı
        Color.FromArgb(149, 117, 205), // Lavanta moru
        Color.FromArgb(77, 182, 172),  // Nane yeşili
        Color.FromArgb(255, 152, 0)    // Şeftali turuncusu
    };

            for (int i = 0; i < 22; i++)
            {
                _ucusanlar.Add(new UcusanOge
                {
                    X = _rnd.Next(0, this.Width),
                    Y = _rnd.Next(0, this.Height),
                    HizY = (float)(_rnd.NextDouble() * 1.2 + 0.5),
                    HizX = (float)(_rnd.NextDouble() * 0.8 - 0.4),
                    Boyut = _rnd.Next(12, 22),
                    Sembol = semboller[_rnd.Next(semboller.Length)],
                    Renk = renkler[_rnd.Next(renkler.Length)]
                });
            }

            // Çizimin pürüzsüz olması için DoubleBuffered açalım
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

            Action<PanelControl> cizimBagla = (pnl) =>
            {
                if (pnl == null) return;
                pnl.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    foreach (var o in _ucusanlar)
                    {
                        using (var f = new Font("Segoe UI Emoji", o.Boyut))
                        using (var b = new SolidBrush(Color.FromArgb(180, o.Renk)))
                        {
                            e.Graphics.DrawString(o.Sembol, f, b, o.X, o.Y);
                        }
                    }
                };
            };

            cizimBagla(_pnlGunluk);
            cizimBagla(_pnlIstatistik);
            cizimBagla(_pnlAiKoc);

            _animasyonTimer = new Timer { Interval = 45 }; // Akıcı ~22 FPS animasyon
            _animasyonTimer.Tick += (s, e) =>
            {
                foreach (var o in _ucusanlar)
                {
                    o.Y += o.HizY;
                    o.X += o.HizX + (float)Math.Sin(o.Y / 25.0) * 0.4f;

                    if (o.Y > this.Height + 20)
                    {
                        o.Y = -20;
                        o.X = _rnd.Next(0, Math.Max(400, this.Width));
                    }
                }
                _pnlGunluk?.Invalidate();
                _pnlIstatistik?.Invalidate();
                _pnlAiKoc?.Invalidate();
            };
            _animasyonTimer.Start();
       
        }
        private void MotivasyonKartiEkle()
        {
            string[] sozler =
            {
        "\"Küçük adımlar, her gün tekrarlandığında büyük sonuçlar doğurur.\"",
        "\"Bugün kendin için yaptığın her iyi şey, yarınki sana bir hediyedir.\"",
        "\"Mükemmel olmaya çalışma; dünden biraz daha iyi olman yeterli.\"",
        "\"Disiplin, o an istediğin ile en çok istediğin şey arasındaki seçimdir.\"",
        "\"Başlamak için harika olmak zorunda değilsin, ama harika olmak için başlamak zorundasın.\"",
        "\"Her yeni gün, yeni bir başlangıç ve temiz bir sayfadır.\"",
        "\"Zorluklar seni durdurmak için değil, ne kadar güçlü olduğunu göstermek için var.\""
    };

            // Sağ boş köşeye şık kart (X: 1015, Y: 98 — KPI kartlarıyla aynı hizada)
            Color pembeArkaPlan = Color.FromArgb(252, 231, 243); // #FCE7F3
            Color morPembeButon = Color.FromArgb(162, 28, 175);  // #A21CAF

            PanelControl cardMot = KartOlustur(1006, 98, 220, 135, pembeArkaPlan);

            LabelControl lblBaslik = new LabelControl
            {
                Text = "GÜNÜN MOTİVASYONU",
                Location = new Point(16, 16),
                Appearance = { Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = _primaryColor, Options = { UseFont = true, UseForeColor = true } }
            };

            LabelControl lblSoz = new LabelControl
            {
                Text = sozler[_rnd.Next(sozler.Length)],
                Location = new Point(16, 44),
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Size = new Size(188, 55),
                Appearance =
        {
            Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
            ForeColor = _textDark,
            TextOptions = { WordWrap = DevExpress.Utils.WordWrap.Wrap },
            Options = { UseFont = true, UseForeColor = true, UseTextOptions = true }
        }
            };

            SimpleButton btnDegistir = new SimpleButton
            {
                Text = "Başka Söz Göster",
                Location = new Point(16, 98),
                Size = new Size(188, 30)
            };
            ButonStilVer(btnDegistir, _secondaryColor, Color.White);
            btnDegistir.Click += (s, e) =>
            {
                lblSoz.Text = sozler[_rnd.Next(sozler.Length)];
            };

            cardMot.Controls.AddRange(new Control[] { lblBaslik, lblSoz, btnDegistir });
            _pnlGunluk.Controls.Add(cardMot);
        }
    }
}
        
    