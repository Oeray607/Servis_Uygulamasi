using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ServisUygulamasi.İşKatmanı;
using ServisUygulamasi.Modeller;
using ServisUygulamasi.Raporlama;

namespace ServisUygulamasi
{
    public partial class Form3 : Form
    {
        private readonly Ogrenciİşlemleri _ogrenciİşlem;

        public Form3()
        {
            InitializeComponent();
            this.MinimumSize = new Size(1074,850);
            SetupLeyoutForForm3();
            _ogrenciİşlem = new Ogrenciİşlemleri();
            mtxtOgrenciTel.Mask = "(999) 000-0000";
            mtxtVeliTel.Mask = "(999) 000-0000";
        }

        public void SetupLeyoutForForm3()
        {

            this.Controls.Clear();
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);
            this.Text = "Öğrenci Listesi Oluşturma Paneli";
            this.MinimumSize = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;

            var tableMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };
            tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F)); // Sol
            tableMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F)); // Sağ
            this.Controls.Add(tableMain);

            // SOL
            materialCard1.Dock = DockStyle.Fill;
            tableMain.Controls.Add(materialCard1, 0, 0);

            // SAĞ
            var rightPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2
            };
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 85F));
            rightPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableMain.Controls.Add(rightPanel, 1, 0);

            //DATAGRID 
            dataGridView1.Dock = DockStyle.Fill;
            rightPanel.Controls.Add(dataGridView1, 0, 0);

            //ALT BUTONLAR
            var bottomButtons = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                Padding = new Padding(15)
            };
            bottomButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
            bottomButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
            bottomButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3F));
            rightPanel.Controls.Add(bottomButtons, 0, 1);

            // Buton ayarları
            button4.Text = "TEMİZLE";
            button4.Dock = DockStyle.Fill;
            button4.BackColor = Color.Firebrick;
            button4.ForeColor = Color.White;
            button4.FlatStyle = FlatStyle.Flat;
            button4.FlatAppearance.BorderSize = 0;
            button4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            button5.Text = "TABLOYU GÖSTER";
            button5.Dock = DockStyle.Fill;
            button5.BackColor = Color.Bisque;
            button5.ForeColor = Color.Black;
            button5.FlatStyle = FlatStyle.Flat;
            button5.FlatAppearance.BorderSize = 0;
            button5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            button3.Text = "LİSTE OLUŞTUR";
            button3.Dock = DockStyle.Fill;
            button3.BackColor = Color.SteelBlue;
            button3.ForeColor = Color.White;
            button3.FlatStyle = FlatStyle.Flat;
            button3.FlatAppearance.BorderSize = 0;
            button3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            bottomButtons.Controls.Add(button4, 0, 0);
            bottomButtons.Controls.Add(button5, 1, 0);
            bottomButtons.Controls.Add(button3, 2, 0);

        }
        private void Temizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtVeliAd.Clear();
            mtxtVeliTel.Clear();
            mtxtOgrenciTel.Clear();
            mtxtSinif.Clear();
            txtAdres.Clear();
            txtOkul.Clear();
            txtFiyat.Clear();
            dateTimePicker1.Value = DateTime.Now;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
                {
                    MessageBox.Show("Lütfen Ad ve Soyad alanlarını doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAd.Focus();
                    return;
                }

                var ogrenci = new OgrenciBilgileri
                {
                    Ad = txtAd.Text,
                    Soyad = txtSoyad.Text,
                    VeliAd = txtVeliAd.Text,
                    VeliTel = mtxtVeliTel.Text,
                    OgrenciTel = mtxtOgrenciTel.Text,
                    Sinif = mtxtSinif.Text,
                    Adres = txtAdres.Text,
                    Okul = txtOkul.Text,
                    Fiyat = decimal.TryParse(txtFiyat.Text, out var fiyat) ? fiyat : 0,
                    KayitTarihi = dateTimePicker1.Value
                };

                _ogrenciİşlem.OgrenciEkle(ogrenci);
                dataGridView1.DataSource = _ogrenciİşlem.OgrencileriGetir();
                Temizle();
                txtAd.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Öğrenci eklenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAd.Focus();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                var ogrenciler = _ogrenciİşlem.OgrencileriGetir();
                dataGridView1.DataSource = ogrenciler;

                if (ogrenciler.Count == 0)
                {
                    MessageBox.Show("Liste boş! Önce öğrenci ekleyin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "PDF Dosyası|*.pdf",
                    Title = "Öğrenci Listesi Kaydet",
                    FileName = "OgrenciListesi.pdf"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ListeOlustur.OgrenciListesiPdf(ogrenciler, sfd.FileName);
                    MessageBox.Show("PDF oluşturuldu!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("PDF oluşturulurken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        private void button4_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Temizle();
            txtAd.Focus();
        }
        private void dataGridView1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hitTest = dataGridView1.HitTest(e.X, e.Y);
                if (hitTest.RowIndex >= 0)
                {
                    dataGridView1.ClearSelection();
                    dataGridView1.Rows[hitTest.RowIndex].Selected = true;
                    contextMenuStrip1.Show(dataGridView1, e.Location);
                }
            }
        }
        private void Sil_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    var row = dataGridView1.SelectedRows[0];
                    int id = (int)row.Cells["ID"].Value;
                    _ogrenciİşlem.OgrenciSil(id);
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = _ogrenciİşlem.OgrencileriGetir();
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Silme işlemi sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Düzenle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    var row = dataGridView1.SelectedRows[0];
                    int id = (int)row.Cells["ID"].Value;

                    var ogrenciler = _ogrenciİşlem.OgrencileriGetir();
                    var o = ogrenciler.FirstOrDefault(x => x.ID == id);
                    if (o != null)
                    {
                        txtAd.Text = o.Ad;
                        txtSoyad.Text = o.Soyad;
                        txtVeliAd.Text = o.VeliAd;
                        mtxtVeliTel.Text = o.VeliTel;
                        mtxtOgrenciTel.Text = o.OgrenciTel;
                        mtxtSinif.Text = o.Sinif;
                        txtAdres.Text = o.Adres;
                        txtOkul.Text = o.Okul;
                        txtFiyat.Text = o.Fiyat.ToString();
                        dateTimePicker1.Value = o.KayitTarihi;
                        _ogrenciİşlem.OgrenciSil(id);
                        dataGridView1.DataSource = null;
                        dataGridView1.DataSource = _ogrenciİşlem.OgrencileriGetir();
                    }
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Düzenleme işlemi sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            try {
            var ogrenciler = _ogrenciİşlem.OgrencileriGetir();
            dataGridView1.DataSource = ogrenciler;
            dataGridView1.Refresh();
                }
            catch(Exception ex) 
            {
                MessageBox.Show("Tablo yüklenirken bir hata oluştu.\n","HATA",MessageBoxButtons.OK
                    , MessageBoxIcon.Warning);
            }
        }
    }
}
