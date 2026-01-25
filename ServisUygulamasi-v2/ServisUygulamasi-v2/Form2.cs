using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ServisUygulamasi.İşKatmanı;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace ServisUygulamasi
{
    public partial class Form2 : Form
    {

        private readonly TarifeIslemleri tarifeIslemleri;

        public Form2(TarifeIslemleri tarifeIslemleri)
        {
            InitializeComponent();
            Tasarim();
            this.tarifeIslemleri = tarifeIslemleri;
            button2.BackColor = Color.Red;
            lblAylik.Visible = false;
            lblYillik.Visible = false;
            lblAyRehberli.Visible = false;
            lblYilRehberli.Visible = false;
            numMesafe.DecimalPlaces = 2;
            numMesafe.Increment = 0.05m;
            numMesafe.Minimum = 0;
            numMesafe.ThousandsSeparator = true;
            this.AcceptButton = button1;

        }

        private void Tasarim() 
        {
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(345,631);
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            button2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            numMesafe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            groupBox1.Text = "Ücretlendirme Detayları";
            groupBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }
        private void Temizle()
        {
            lblAylik.Text = "";
            lblYillik.Text = "";
            lblAyRehberli.Text = "";
            lblYilRehberli.Text = "";
            lblAylik.Visible = true;
            lblYillik.Visible = true;
            lblAyRehberli.Visible = true;
            lblYilRehberli.Visible = true;
            numMesafe.Value = 0;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            decimal mesafe = numMesafe.Value;
            decimal aylikUcret = tarifeIslemleri.HesaplaAylikUcret((double)mesafe);
            decimal yillikUcret = tarifeIslemleri.HesaplaYillikUcret((double)mesafe);
            decimal aylikRehberli = aylikUcret * 1.35m;
            decimal yillikRehberli = yillikUcret * 1.35m;



            if (aylikUcret < 0 || yillikUcret < 0)
            {
                Temizle();
                MessageBox.Show("Bu mesafe için tarife bulunamadı.");
                return;
            }

            lblAylik.Text = $"Aylık Ücret: {aylikUcret:N2} TL";
            lblYillik.Text = $"Yıllık Ücret: {yillikUcret:N2} TL";
            lblAyRehberli.Text = $"Rehberli Aylık Ücret: {aylikRehberli:N2} TL";
            lblYilRehberli.Text = $"Rehberli Yıllık Ücret: {yillikRehberli:N2} TL";

            lblAylik.Visible = true;
            lblYillik.Visible = true;
            lblAyRehberli.Visible = true;
            lblYilRehberli.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void numMesafe_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; /* ses */
                button1.PerformClick();

            }
        }
    }
}
