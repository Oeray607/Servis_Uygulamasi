namespace ServisUygulamasi
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            materialCard1 = new MaterialSkin.Controls.MaterialCard();
            button2 = new Button();
            button1 = new Button();
            mtxtVeliTel = new MaskedTextBox();
            mtxtSinif = new MaskedTextBox();
            txtFiyat = new TextBox();
            txtSoyad = new TextBox();
            lblFiyat = new Label();
            txtOkul = new TextBox();
            txtAd = new TextBox();
            lblVeliTel = new Label();
            txtVeliAd = new TextBox();
            lblVeliAd = new Label();
            txtAdres = new MaterialSkin.Controls.MaterialMultiLineTextBox2();
            mtxtOgrenciTel = new MaskedTextBox();
            dateTimePicker1 = new DateTimePicker();
            lblKTarih = new Label();
            lblAdres = new Label();
            lblOkul = new Label();
            lblSinif = new Label();
            lblOgrenciTel = new Label();
            lblSoyad = new Label();
            lblAd = new Label();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            button3 = new Button();
            button4 = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            Sil = new ToolStripMenuItem();
            Düzenle = new ToolStripMenuItem();
            button5 = new Button();
            materialCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // materialCard1
            // 
            materialCard1.BackColor = Color.FromArgb(255, 255, 255);
            materialCard1.Controls.Add(button2);
            materialCard1.Controls.Add(button1);
            materialCard1.Controls.Add(mtxtVeliTel);
            materialCard1.Controls.Add(mtxtSinif);
            materialCard1.Controls.Add(txtFiyat);
            materialCard1.Controls.Add(txtSoyad);
            materialCard1.Controls.Add(lblFiyat);
            materialCard1.Controls.Add(txtOkul);
            materialCard1.Controls.Add(txtAd);
            materialCard1.Controls.Add(lblVeliTel);
            materialCard1.Controls.Add(txtVeliAd);
            materialCard1.Controls.Add(lblVeliAd);
            materialCard1.Controls.Add(txtAdres);
            materialCard1.Controls.Add(mtxtOgrenciTel);
            materialCard1.Controls.Add(dateTimePicker1);
            materialCard1.Controls.Add(lblKTarih);
            materialCard1.Controls.Add(lblAdres);
            materialCard1.Controls.Add(lblOkul);
            materialCard1.Controls.Add(lblSinif);
            materialCard1.Controls.Add(lblOgrenciTel);
            materialCard1.Controls.Add(lblSoyad);
            materialCard1.Controls.Add(lblAd);
            materialCard1.Depth = 0;
            materialCard1.ForeColor = Color.FromArgb(222, 0, 0, 0);
            materialCard1.Location = new Point(23, 55);
            materialCard1.Margin = new Padding(14);
            materialCard1.MouseState = MaterialSkin.MouseState.HOVER;
            materialCard1.Name = "materialCard1";
            materialCard1.Padding = new Padding(14);
            materialCard1.Size = new Size(444, 736);
            materialCard1.TabIndex = 0;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.Location = new Point(35, 626);
            button2.Name = "button2";
            button2.Size = new Size(138, 48);
            button2.TabIndex = 19;
            button2.Text = "Temizle";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.DeepSkyBlue;
            button1.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(220, 608);
            button1.Name = "button1";
            button1.Size = new Size(215, 96);
            button1.TabIndex = 11;
            button1.Text = "Öğrenci Ekle";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // mtxtVeliTel
            // 
            mtxtVeliTel.Location = new Point(124, 317);
            mtxtVeliTel.Name = "mtxtVeliTel";
            mtxtVeliTel.Size = new Size(206, 27);
            mtxtVeliTel.TabIndex = 7;
            // 
            // mtxtSinif
            // 
            mtxtSinif.Location = new Point(130, 167);
            mtxtSinif.Name = "mtxtSinif";
            mtxtSinif.Size = new Size(200, 27);
            mtxtSinif.TabIndex = 4;
            // 
            // txtFiyat
            // 
            txtFiyat.Location = new Point(124, 393);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.Size = new Size(206, 27);
            txtFiyat.TabIndex = 8;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(130, 67);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(200, 27);
            txtSoyad.TabIndex = 2;
            // 
            // lblFiyat
            // 
            lblFiyat.AutoSize = true;
            lblFiyat.Location = new Point(44, 400);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(43, 20);
            lblFiyat.TabIndex = 7;
            lblFiyat.Text = "Fiyat:";
            // 
            // txtOkul
            // 
            txtOkul.Location = new Point(130, 217);
            txtOkul.Name = "txtOkul";
            txtOkul.Size = new Size(200, 27);
            txtOkul.TabIndex = 5;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(130, 17);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(200, 27);
            txtAd.TabIndex = 1;
            // 
            // lblVeliTel
            // 
            lblVeliTel.AutoSize = true;
            lblVeliTel.Location = new Point(35, 324);
            lblVeliTel.Name = "lblVeliTel";
            lblVeliTel.Size = new Size(59, 20);
            lblVeliTel.TabIndex = 3;
            lblVeliTel.Text = "Veli Tel:";
            // 
            // txtVeliAd
            // 
            txtVeliAd.Location = new Point(130, 267);
            txtVeliAd.Name = "txtVeliAd";
            txtVeliAd.Size = new Size(200, 27);
            txtVeliAd.TabIndex = 6;
            // 
            // lblVeliAd
            // 
            lblVeliAd.AutoSize = true;
            lblVeliAd.Location = new Point(35, 274);
            lblVeliAd.Name = "lblVeliAd";
            lblVeliAd.Size = new Size(59, 20);
            lblVeliAd.TabIndex = 2;
            lblVeliAd.Text = "Veli Ad:";
            // 
            // txtAdres
            // 
            txtAdres.AnimateReadOnly = false;
            txtAdres.BackgroundImageLayout = ImageLayout.None;
            txtAdres.CharacterCasing = CharacterCasing.Normal;
            txtAdres.Depth = 0;
            txtAdres.HideSelection = true;
            txtAdres.Location = new Point(124, 450);
            txtAdres.MaxLength = 32767;
            txtAdres.MouseState = MaterialSkin.MouseState.OUT;
            txtAdres.Name = "txtAdres";
            txtAdres.PasswordChar = '\0';
            txtAdres.ReadOnly = false;
            txtAdres.ScrollBars = ScrollBars.None;
            txtAdres.SelectedText = "";
            txtAdres.SelectionLength = 0;
            txtAdres.SelectionStart = 0;
            txtAdres.ShortcutsEnabled = true;
            txtAdres.Size = new Size(267, 88);
            txtAdres.TabIndex = 9;
            txtAdres.TabStop = false;
            txtAdres.TextAlign = HorizontalAlignment.Left;
            txtAdres.UseSystemPasswordChar = false;
            // 
            // mtxtOgrenciTel
            // 
            mtxtOgrenciTel.Location = new Point(130, 117);
            mtxtOgrenciTel.Name = "mtxtOgrenciTel";
            mtxtOgrenciTel.Size = new Size(200, 27);
            mtxtOgrenciTel.TabIndex = 3;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(124, 548);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(295, 27);
            dateTimePicker1.TabIndex = 10;
            // 
            // lblKTarih
            // 
            lblKTarih.AutoSize = true;
            lblKTarih.Location = new Point(17, 555);
            lblKTarih.Name = "lblKTarih";
            lblKTarih.Size = new Size(84, 20);
            lblKTarih.TabIndex = 9;
            lblKTarih.Text = "Kayıt Tarihi:";
            // 
            // lblAdres
            // 
            lblAdres.AutoSize = true;
            lblAdres.Location = new Point(37, 450);
            lblAdres.Name = "lblAdres";
            lblAdres.Size = new Size(50, 20);
            lblAdres.TabIndex = 8;
            lblAdres.Text = "Adres:";
            // 
            // lblOkul
            // 
            lblOkul.AutoSize = true;
            lblOkul.Location = new Point(53, 224);
            lblOkul.Name = "lblOkul";
            lblOkul.Size = new Size(42, 20);
            lblOkul.TabIndex = 6;
            lblOkul.Text = "Okul:";
            // 
            // lblSinif
            // 
            lblSinif.AutoSize = true;
            lblSinif.Location = new Point(53, 174);
            lblSinif.Name = "lblSinif";
            lblSinif.Size = new Size(41, 20);
            lblSinif.TabIndex = 5;
            lblSinif.Text = "Sınıf:";
            // 
            // lblOgrenciTel
            // 
            lblOgrenciTel.AutoSize = true;
            lblOgrenciTel.Location = new Point(11, 124);
            lblOgrenciTel.Name = "lblOgrenciTel";
            lblOgrenciTel.Size = new Size(87, 20);
            lblOgrenciTel.TabIndex = 4;
            lblOgrenciTel.Text = "Öğrenci Tel:";
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(45, 74);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(53, 20);
            lblSoyad.TabIndex = 1;
            lblSoyad.Text = "Soyad:";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(67, 24);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(31, 20);
            lblAd.TabIndex = 0;
            lblAd.Text = "Ad:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label1.Location = new Point(323, 9);
            label1.Name = "label1";
            label1.Size = new Size(399, 32);
            label1.TabIndex = 1;
            label1.Text = "Öğrenci Listesi Oluşturma Paneli";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(498, 55);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(546, 645);
            dataGridView1.TabIndex = 2;
            dataGridView1.TabStop = false;
            dataGridView1.MouseDown += dataGridView1_MouseDown;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ActiveCaption;
            button3.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button3.Location = new Point(777, 706);
            button3.Name = "button3";
            button3.Size = new Size(267, 85);
            button3.TabIndex = 3;
            button3.Text = "LİSTE OLUŞTUR";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Red;
            button4.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button4.Location = new Point(498, 706);
            button4.Name = "button4";
            button4.Size = new Size(130, 85);
            button4.TabIndex = 4;
            button4.Text = "TEMİZLE";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { Sil, Düzenle });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(133, 52);
            // 
            // Sil
            // 
            Sil.Name = "Sil";
            Sil.Size = new Size(132, 24);
            Sil.Text = "Sil";
            Sil.Click += Sil_Click;
            // 
            // Düzenle
            // 
            Düzenle.Name = "Düzenle";
            Düzenle.Size = new Size(132, 24);
            Düzenle.Text = "Düzenle";
            Düzenle.Click += Düzenle_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.Cornsilk;
            button5.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button5.Location = new Point(634, 706);
            button5.Name = "button5";
            button5.Size = new Size(137, 85);
            button5.TabIndex = 5;
            button5.Text = "TABLOYU\r\nGÖSTER";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1056, 803);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Controls.Add(materialCard1);
            Name = "Form3";
            StartPosition = FormStartPosition.CenterScreen;
            materialCard1.ResumeLayout(false);
            materialCard1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MaterialSkin.Controls.MaterialCard materialCard1;
        private Label label1;
        private Label lblOkul;
        private Label lblSinif;
        private Label lblOgrenciTel;
        private Label lblVeliTel;
        private Label lblVeliAd;
        private Label lblSoyad;
        private Label lblAd;
        private Label lblKTarih;
        private Label lblAdres;
        private Label lblFiyat;
        private DateTimePicker dateTimePicker1;
        private MaterialSkin.Controls.MaterialMultiLineTextBox2 txtAdres;
        private MaskedTextBox mtxtOgrenciTel;
        private MaskedTextBox mtxtSinif;
        private TextBox txtAd;
        private TextBox txtOkul;
        private TextBox txtFiyat;
        private TextBox txtVeliAd;
        private TextBox txtSoyad;
        private MaskedTextBox mtxtVeliTel;
        private Button button2;
        private Button button1;
        private DataGridView dataGridView1;
        private Button button3;
        private Button button4;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem Sil;
        private ToolStripMenuItem Düzenle;
        private Button button5;
    }
}