using GMap.NET.MapProviders;
using GMap.NET;
using System.Net;
using GMap.NET.WindowsForms.Markers;
using GMap.NET.WindowsForms;
using Newtonsoft.Json;
using System.Globalization;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Drawing;
using ServisUygulamasi.İşKatmanı;
using static ServisUygulamasi.İşKatmanı.Konumİşlemleri;
using MaterialSkin.Controls;
using MaterialSkin;
using System.Security.Cryptography;
using System.Diagnostics;

namespace ServisUygulamasi
{
    public partial class Form1 : MaterialForm
    {
        private PointLatLng evKoordinat;
        private PointLatLng okulKoordinat;
        private bool evManuelAtama = false;
        private bool okulManuelAtama = false;

        private TarifeIslemleri tarifeIslemleri;
        private Konumİşlemleri konumIslemleri;

        private CancellationTokenSource evCts;
        private CancellationTokenSource okulCts;


        private readonly MaterialSkinManager materialSkinManager;

        public Form1()
        {
            InitializeComponent();
            SetupLayout();

            // Material Tasarim
            materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Blue600,
                Primary.Blue700,
                Primary.Blue200,
                Accent.LightBlue200,
                TextShade.WHITE
            );
            // Material Tasarım Sonu



            tarifeIslemleri = new TarifeIslemleri();
            konumIslemleri = new Konumİşlemleri();

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            gMapControl1.MapProvider = GMapProviders.GoogleMap;
            GMaps.Instance.Mode = AccessMode.ServerOnly;
            gMapControl1.Position = new PointLatLng(41.015137, 28.979530); // İstanbul
            gMapControl1.MinZoom = 5;
            gMapControl1.MaxZoom = 18;
            gMapControl1.Zoom = 10;
            gMapControl1.CanDragMap = false;
            gMapControl1.MouseWheelZoomEnabled = false;
            gMapControl1.IgnoreMarkerOnMouseWheel = true;
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.MarqueeAnimationSpeed = 30;
            progressBar1.Visible = false;
            lblAylik.Visible = false;
            lblYillik.Visible = false;
            lblSonuc.Visible = false;
            lblAyRehberli.Visible = false;
            lblYilRehberli.Visible = false;
            txtEvAdres.TabIndex = 0;
            txtOkulAdres.TabIndex = 1;
            button2.TabIndex = 2;
            // FORM genel font ayarı
            this.Font = new Font("Segoe UI Variable Display", 10F, FontStyle.Regular);
            // Label Color
            lblOgrenci.ForeColor = Color.FromArgb(33, 150, 243);
            lblOkul.ForeColor = Color.FromArgb(33, 150, 243);
            // Label Font
            lblOgrenci.Font = new Font("Segoe UI Semibold", 14, FontStyle.Bold);
            lblOkul.Font = new Font("Segoe UI Semibold", 14, FontStyle.Bold);
            lblSonuc.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblAylik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblYillik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAyRehberli.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblYilRehberli.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Color primaryGreen = Color.FromArgb(40, 167, 69);
            Color hoverGreen = Color.FromArgb(33, 136, 56);
            Color dangerRed = Color.FromArgb(200, 35, 51);
            Color hoverRed = Color.FromArgb(170, 30, 45);
            Color blue = Color.FromArgb(70, 130, 180);
            Color hoverBlue = Color.FromArgb(55, 105, 155);
            Color gray = Color.FromArgb(100, 116, 139);
            Color hoverGray = Color.FromArgb(80, 90, 105);
            ApplyModernButtonStyle(button2, primaryGreen, hoverGreen);   // HESAPLA
            ApplyModernButtonStyle(button3, blue, hoverBlue);            // KM HESAP
            ApplyModernButtonStyle(button4, dangerRed, hoverRed);        // TEMİZLE
            ApplyModernButtonStyle(button1, gray, hoverGray);            // ÖĞRENCİ LİSTESİ

        }

        public void Tasarim()
        {

        }

        private void HaritayıTemizle(GMapControl gMapControl)
        {
            gMapControl.Overlays.Clear();
            gMapControl.Refresh();
            gMapControl.Position = new PointLatLng(41.015137, 28.979530);
            gMapControl.MinZoom = 5;
            gMapControl.MaxZoom = 18;
            gMapControl.Zoom = 10; gMapControl.CanDragMap = false;
            gMapControl.MouseWheelZoomEnabled = false;
            gMapControl.IgnoreMarkerOnMouseWheel = true;
        }

        void ApplyModernButtonStyle(Button btn, Color bgColor, Color hoverColor)
        {
            btn.Dock = DockStyle.Fill;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI Variable Display", 11F, FontStyle.Bold);
            btn.ForeColor = Color.White;
            btn.BackColor = bgColor;

            // Hafif gölge efekti
            btn.FlatAppearance.MouseOverBackColor = hoverColor;
            btn.FlatAppearance.MouseDownBackColor = hoverColor;
            btn.Padding = new Padding(0);
            btn.Margin = new Padding(5);

            // Hover’da parlama efekti (animasyon simülasyonu)
            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = hoverColor;
                btn.Cursor = Cursors.Hand;
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = bgColor;
                btn.Cursor = Cursors.Default;
            };
        }

        private void SetupLayout()
        {
            this.Controls.Clear();
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.MinimumSize = new System.Drawing.Size(1200, 720);

            // ANA TABLO
            var tableLayoutMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F)); // Sol taraf
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F)); // Sağ taraf
            this.Controls.Add(tableLayoutMain);

            // SOL TARAF
            var leftLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2
            };
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 260F)); // listbox boy
            leftLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutMain.Controls.Add(leftLayout, 0, 0);
            var panelTopInputs = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                Padding = new Padding(10, 10, 10, 0)
            };
            // Listbox en
            panelTopInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panelTopInputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            leftLayout.Controls.Add(panelTopInputs, 0, 0);

            var panelOgrenci = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                Padding = new Padding(0, 0, 5, 0)
            };
            panelOgrenci.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panelOgrenci.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panelOgrenci.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelOgrenci.Controls.Add(lblOgrenci, 0, 0);
            panelOgrenci.Controls.Add(txtEvAdres, 0, 1);
            lstEvOneri.Dock = DockStyle.Fill;
            panelOgrenci.Controls.Add(lstEvOneri, 0, 2);
            panelTopInputs.Controls.Add(panelOgrenci, 0, 0);

            var panelOkul = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                Padding = new Padding(5, 0, 0, 0)
            };
            panelOkul.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panelOkul.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panelOkul.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelOkul.Controls.Add(lblOkul, 0, 0);
            panelOkul.Controls.Add(txtOkulAdres, 0, 1);
            lstOkulOneri.Dock = DockStyle.Fill;
            panelOkul.Controls.Add(lstOkulOneri, 0, 2);
            panelTopInputs.Controls.Add(panelOkul, 1, 0);

            // HARITA
            var panelMapContainer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 1,
                BackColor = System.Drawing.Color.White
            };
            panelMapContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelMapContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            leftLayout.Controls.Add(panelMapContainer, 0, 1);


            progressBar1.Dock = DockStyle.Top;  
            progressBar1.Height = 6;      
            progressBar1.Visible = false;
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.MarqueeAnimationSpeed = 30;
            panelMapContainer.Controls.Add(progressBar1, 0, 0);
            gMapControl1.Dock = DockStyle.Fill;
            panelMapContainer.Controls.Add(gMapControl1, 0, 0);
            progressBar1.BringToFront();

            // SAĞ TARAF
            var panelRightActions = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15),
                RowCount = 3,
                BackColor = System.Drawing.Color.White
            };

            panelRightActions.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));   // Hesapla butonu
            panelRightActions.RowStyles.Add(new RowStyle(SizeType.Percent, 75F));    // Ücretlendirme
            panelRightActions.RowStyles.Add(new RowStyle(SizeType.Absolute, 300F));  // Alt butonlar
            tableLayoutMain.Controls.Add(panelRightActions, 1, 0);
            button2.Text = "HESAPLA";
            button2.Dock = DockStyle.Fill;
            panelRightActions.Controls.Add(button2, 0, 0);


            var grpHesap = new GroupBox
            {
                Text = "Ücretlendirme Detayları",
                Dock = DockStyle.Fill,
            };

            var layoutSonuclar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 5
            };
            // esit boyut
            for (int i = 0; i < 5; i++) 
            {
                layoutSonuclar.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            }

            layoutSonuclar.Controls.Add(lblSonuc, 0, 0);
            layoutSonuclar.Controls.Add(lblAylik, 0, 1);
            layoutSonuclar.Controls.Add(lblYillik, 0, 2);
            layoutSonuclar.Controls.Add(lblAyRehberli, 0, 3);
            layoutSonuclar.Controls.Add(lblYilRehberli, 0, 4);

            grpHesap.Controls.Add(layoutSonuclar);
            panelRightActions.Controls.Add(grpHesap, 0, 1);

            var bottomButtons = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                Padding = new Padding(5)
            };
            bottomButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3F));
            bottomButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3F));
            bottomButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3F));

            button4.Text = "Temizle";
            button4.Dock = DockStyle.Fill;
            bottomButtons.Controls.Add(button4, 0, 0);

            button3.Text = "Öğrenci Listesi"; 
            button3.Dock = DockStyle.Fill;
            bottomButtons.Controls.Add(button3, 0, 1);

            button1.Text = "KM Bilgisine Göre Hesap";
            button1.Dock = DockStyle.Fill;
            bottomButtons.Controls.Add(button1, 0, 2);

            panelRightActions.Controls.Add(bottomButtons, 0, 2);
        }
        private void Temizle()
        {
            HaritayıTemizle(gMapControl1);
            txtEvAdres.Clear();
            txtOkulAdres.Clear();
            lblSonuc.Text = "";
            lblAylik.Text = "";
            lblYillik.Text = "";
            lblAyRehberli.Text = "";
            lblYilRehberli.Text = "";
            lblSonuc.Visible = false;
            lblAylik.Visible = false;
            lblYillik.Visible = false;
            lblAyRehberli.Visible = false;
            lblYilRehberli.Visible = false;
            progressBar1.Visible = false;
            lstEvOneri.Items.Clear();
            lstOkulOneri.Items.Clear();
            evKoordinat = new PointLatLng(0, 0);
            okulKoordinat = new PointLatLng(0, 0);
        }
        private void RotaCiz(List<PointLatLng> points)
        {
            gMapControl1.Overlays.Clear();
            gMapControl1.Refresh();

            try
            {
                var r = new GMapRoute(points, "rota") { Stroke = new Pen(Color.Red, 3) };

                var markers = new GMapOverlay("markers");
                markers.Markers.Add(new GMarkerGoogle(points.First(), GMarkerGoogleType.green_dot));
                markers.Markers.Add(new GMarkerGoogle(points.Last(), GMarkerGoogleType.red_dot));

                var routes = new GMapOverlay("routes");
                routes.Routes.Add(r);

                gMapControl1.Overlays.Clear();
                gMapControl1.Refresh();
                gMapControl1.Overlays.Add(markers);
                gMapControl1.Overlays.Add(routes);

                gMapControl1.ZoomAndCenterRoutes("routes");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rota çizim hatası: " + ex.Message);
            }
        }
        // Km Bilgisine Göre Hesapla Butonu
        private void button1_Click(object sender, EventArgs e)
        {
            Form2 manuel = new Form2(tarifeIslemleri);
            manuel.ShowDialog();
        }

        // Hesapla Butonu
        private async void button2_Click(object sender, EventArgs e)
        {

            gMapControl1.Overlays.Clear();
            gMapControl1.Refresh();
            gMapControl1.CanDragMap = true;
            gMapControl1.MouseWheelZoomEnabled = true;
            gMapControl1.IgnoreMarkerOnMouseWheel = false;
            lblAylik.Visible = true;
            lblYillik.Visible = true;
            lblSonuc.Visible = true;
            lblAyRehberli.Visible = true;
            lblYilRehberli.Visible = true;

            try
            {

                gMapControl1.Overlays.Clear();
                progressBar1.Visible = true;
                lblSonuc.Text = "";
                lblAylik.Text = "";
                lblYillik.Text = "";
                lblAyRehberli.Text = "";
                lblYilRehberli.Text = "";

                if (!string.IsNullOrWhiteSpace(txtEvAdres.Text))
                {
                    evKoordinat = konumIslemleri.GetCoordinates(txtEvAdres.Text);
                }
                else
                {
                    evKoordinat = new PointLatLng(0, 0);
                }

                if (!string.IsNullOrWhiteSpace(txtOkulAdres.Text))
                {
                    okulKoordinat = konumIslemleri.GetCoordinates(txtOkulAdres.Text);
                }
                else
                {
                    okulKoordinat = new PointLatLng(0, 0);
                }


                if ((evKoordinat.Lat == 0 && evKoordinat.Lng == 0) && !string.IsNullOrWhiteSpace(txtEvAdres.Text))
                {
                    evKoordinat = konumIslemleri.GetCoordinates(txtEvAdres.Text);
                }

                if ((okulKoordinat.Lat == 0 && okulKoordinat.Lng == 0) && !string.IsNullOrWhiteSpace(txtOkulAdres.Text))
                {
                    okulKoordinat = konumIslemleri.GetCoordinates(txtOkulAdres.Text);
                }

                if ((evKoordinat.Lat == 0 && evKoordinat.Lng == 0) || (okulKoordinat.Lat == 0 && okulKoordinat.Lng == 0))
                {
                    progressBar1.Visible = false;
                    MessageBox.Show("Adres bulunamadı veya seçilmedi.");
                    return;
                }

                /* Mesafeyi hesapla */
                double mesafe = await konumIslemleri.MesafeHesaplaAsync(evKoordinat, okulKoordinat);

                /* Rota noktalarını al */
                var rotaNoktalari = await konumIslemleri.RotaNoktalariniAlAsync(evKoordinat, okulKoordinat);

                /* Rota çizimi */
                if (rotaNoktalari.Count > 0)
                    RotaCiz(rotaNoktalari);

                decimal aylikUcret = tarifeIslemleri.HesaplaAylikUcret(mesafe);
                decimal yillikUcret = tarifeIslemleri.HesaplaYillikUcret(mesafe);
                decimal aylikRehberli = aylikUcret * 1.35m;
                decimal yillikRehberli = yillikUcret * 1.35m;

                if (aylikUcret == -1 || yillikUcret == -1)
                {
                    lblSonuc.Text = "Bu mesafe için tarife bulunamadı.";
                    lblAylik.Text = "";
                    lblYillik.Text = "";
                    lblAyRehberli.Text = "";
                    lblYilRehberli.Text = "";
                    return;
                }

                lblAylik.Text ="--> "+ $"Aylık Ücret: {aylikUcret:N2} TL";
                lblYillik.Text ="--> "+ $"Yıllık Ücret: {yillikUcret:N2} TL";
                lblAyRehberli.Text ="--> "+ $"Aylık (Rehberli): {aylikRehberli:N2} TL";
                lblYilRehberli.Text ="--> "+ $"Yıllık (Rehberli): {yillikRehberli:N2} TL";
                lblSonuc.Text ="--> "+ $"Toplam Mesafe: {mesafe:N2} km";
                progressBar1.Visible = false;
            }


            catch (Exception ex)
            {
                string hataMesaji;

                if (ex.Message.Contains("network", StringComparison.OrdinalIgnoreCase) ||
                    ex.Message.Contains("connection", StringComparison.OrdinalIgnoreCase))
                {
                    hataMesaji = "İnternet bağlantısı kesildi veya harita servisine ulaşılamıyor.";
                }
                else if (ex is TimeoutException)
                {
                    hataMesaji = "İstek zaman aşımına uğradı. Lütfen tekrar deneyin.";
                }
                else
                {
                    hataMesaji = "Beklenmeyen bir hata oluştu: " + ex.Message;
                }

                MessageBox.Show(hataMesaji, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

                gMapControl1.Overlays.Clear();
                lblSonuc.Text = "";
                lblAylik.Text = "";
                lblYillik.Text = "";
                lblAyRehberli.Text = "";
                lblYilRehberli.Text = "";
            }
            finally
            {
                progressBar1.Visible = false;
            }
        }
        /* Öğrenci Listesi Butonu */
        private void button3_Click(object sender, EventArgs e)
        {
            Form3 OgrenciListesi = new Form3();
            OgrenciListesi.ShowDialog();
        }
        /* Temizle Butonu */
        private void button4_Click(object sender, EventArgs e)
        {
            Temizle();
        }
        private void lstEvOneri_SelectedIndexChanged(object sender, EventArgs e)
        {
            {
                if (lstEvOneri.SelectedItem is MaterialListBoxItem selectedItem)
                {
                    evManuelAtama = true;
                    txtEvAdres.Text = selectedItem.Text;


                    if (selectedItem.Tag is NominatimResult secilen)
                    {
                        evKoordinat = new PointLatLng(double.Parse(secilen.Lat, CultureInfo.InvariantCulture),
                            double.Parse(secilen.Lon, CultureInfo.InvariantCulture));
                    }
                    lstEvOneri.Items.Clear();
                    evManuelAtama = false;
                }
            }

        }
        private void lstOkulOneri_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstOkulOneri.SelectedItem is MaterialListBoxItem selectedItem)
            {
                okulManuelAtama = true;
                txtOkulAdres.Text = selectedItem.Text;
                if (selectedItem.Tag is NominatimResult secilen)
                {
                    okulKoordinat = new PointLatLng(double.Parse(secilen.Lat, CultureInfo.InvariantCulture),
                        double.Parse(secilen.Lon, CultureInfo.InvariantCulture));
                }
                lstOkulOneri.Items.Clear();
                okulManuelAtama = false;
            }
        }
        private async void txtEvAdres_TextChanged(object sender, EventArgs e)
        {
            if (evManuelAtama) return;
            string query = txtEvAdres.Text.Trim();
            if (query.Length < 2)
            {
                lstEvOneri.Items.Clear();
                return;
            }
            evCts?.Cancel();
            evCts = new CancellationTokenSource();
            var token = evCts.Token;
            try
            {
                await Task.Delay(400, token);
                if (token.IsCancellationRequested)
                    return;
                var suggestions = await konumIslemleri.GetAddressSuggestionsAsync(query);
                if (token.IsCancellationRequested)
                    return;
                lstEvOneri.Items.Clear();
                foreach (var suggestion in suggestions)
                {
                    var item = new MaterialListBoxItem(suggestion) { Tag = suggestion };
                    lstEvOneri.Items.Add(item);
                }
                lstEvOneri.Visible = lstEvOneri.Items.Count > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ev öneri hatası: " + ex.Message);
                lstEvOneri.Items.Clear();
            }
        }
        private async void txtOkulAdres_TextChanged(object sender, EventArgs e)
        {
            if (okulManuelAtama) return;
            string query = txtOkulAdres.Text.Trim();
            if (query.Length < 2)
            {
                lstOkulOneri.Items.Clear();
                return;
            }
            okulCts?.Cancel();
            okulCts = new CancellationTokenSource();
            var token = okulCts.Token;
            try
            {
                await Task.Delay(400, token);
                if (token.IsCancellationRequested)
                    return;
                var suggestions = await konumIslemleri.GetAddressSuggestionsAsync(query);
                if (token.IsCancellationRequested)
                    return;
                lstOkulOneri.Items.Clear();
                foreach (var suggestion in suggestions)
                {
                    var item = new MaterialListBoxItem(suggestion) { Tag = suggestion };
                    lstOkulOneri.Items.Add(item);
                }
                lstOkulOneri.Visible = lstOkulOneri.Items.Count > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Okul öneri hatası: " + ex.Message);
                lstOkulOneri.Items.Clear();
            }
        }
    }
}
