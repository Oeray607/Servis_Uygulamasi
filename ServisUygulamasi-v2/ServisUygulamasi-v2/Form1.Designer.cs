namespace ServisUygulamasi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            lblSonuc = new Label();
            button2 = new Button();
            lblOgrenci = new Label();
            lblOkul = new Label();
            lblAylik = new Label();
            lblYillik = new Label();
            txtEvAdres = new MaterialSkin.Controls.MaterialTextBox2();
            txtOkulAdres = new MaterialSkin.Controls.MaterialTextBox2();
            lstEvOneri = new MaterialSkin.Controls.MaterialListBox();
            lstOkulOneri = new MaterialSkin.Controls.MaterialListBox();
            progressBar1 = new ProgressBar();
            lblAyRehberli = new Label();
            lblYilRehberli = new Label();
            button3 = new Button();
            button4 = new Button();
            gMapControl1 = new GMap.NET.WindowsForms.GMapControl();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(1664, 227);
            button1.Name = "button1";
            button1.Size = new Size(152, 78);
            button1.TabIndex = 0;
            button1.Text = "KM Bilgisine Göre Hesap";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // lblSonuc
            // 
            lblSonuc.AutoSize = true;
            lblSonuc.Location = new Point(1401, 70);
            lblSonuc.Name = "lblSonuc";
            lblSonuc.Size = new Size(50, 20);
            lblSonuc.TabIndex = 4;
            lblSonuc.Text = "label1";
            // 
            // button2
            // 
            button2.BackColor = Color.CornflowerBlue;
            button2.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.ForeColor = SystemColors.ControlText;
            button2.Location = new Point(1196, 67);
            button2.Name = "button2";
            button2.Size = new Size(147, 221);
            button2.TabIndex = 3;
            button2.Text = "Hesapla";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // lblOgrenci
            // 
            lblOgrenci.AutoSize = true;
            lblOgrenci.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblOgrenci.Location = new Point(17, 96);
            lblOgrenci.Name = "lblOgrenci";
            lblOgrenci.Size = new Size(144, 23);
            lblOgrenci.TabIndex = 11;
            lblOgrenci.Text = "Öğrenci Adresi:";
            // 
            // lblOkul
            // 
            lblOkul.AutoSize = true;
            lblOkul.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblOkul.Location = new Point(599, 96);
            lblOkul.Name = "lblOkul";
            lblOkul.Size = new Size(118, 23);
            lblOkul.TabIndex = 12;
            lblOkul.Text = "Okul Adresi:";
            // 
            // lblAylik
            // 
            lblAylik.AutoSize = true;
            lblAylik.Location = new Point(1401, 133);
            lblAylik.Name = "lblAylik";
            lblAylik.Size = new Size(50, 20);
            lblAylik.TabIndex = 13;
            lblAylik.Text = "label3";
            // 
            // lblYillik
            // 
            lblYillik.AutoSize = true;
            lblYillik.Location = new Point(1401, 171);
            lblYillik.Name = "lblYillik";
            lblYillik.Size = new Size(50, 20);
            lblYillik.TabIndex = 14;
            lblYillik.Text = "label4";
            // 
            // txtEvAdres
            // 
            txtEvAdres.AnimateReadOnly = false;
            txtEvAdres.BackgroundImageLayout = ImageLayout.None;
            txtEvAdres.CharacterCasing = CharacterCasing.Normal;
            txtEvAdres.Depth = 0;
            txtEvAdres.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEvAdres.HideSelection = true;
            txtEvAdres.LeadingIcon = null;
            txtEvAdres.Location = new Point(181, 78);
            txtEvAdres.MaxLength = 32767;
            txtEvAdres.MouseState = MaterialSkin.MouseState.OUT;
            txtEvAdres.Name = "txtEvAdres";
            txtEvAdres.PasswordChar = '\0';
            txtEvAdres.PrefixSuffixText = null;
            txtEvAdres.ReadOnly = false;
            txtEvAdres.RightToLeft = RightToLeft.No;
            txtEvAdres.SelectedText = "";
            txtEvAdres.SelectionLength = 0;
            txtEvAdres.SelectionStart = 0;
            txtEvAdres.ShortcutsEnabled = true;
            txtEvAdres.Size = new Size(312, 48);
            txtEvAdres.TabIndex = 1;
            txtEvAdres.TabStop = false;
            txtEvAdres.TextAlign = HorizontalAlignment.Left;
            txtEvAdres.TrailingIcon = null;
            txtEvAdres.UseSystemPasswordChar = false;
            txtEvAdres.TextChanged += txtEvAdres_TextChanged;
            // 
            // txtOkulAdres
            // 
            txtOkulAdres.AnimateReadOnly = false;
            txtOkulAdres.BackgroundImageLayout = ImageLayout.None;
            txtOkulAdres.CharacterCasing = CharacterCasing.Normal;
            txtOkulAdres.Depth = 0;
            txtOkulAdres.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtOkulAdres.HideSelection = true;
            txtOkulAdres.LeadingIcon = null;
            txtOkulAdres.Location = new Point(725, 78);
            txtOkulAdres.MaxLength = 32767;
            txtOkulAdres.MouseState = MaterialSkin.MouseState.OUT;
            txtOkulAdres.Name = "txtOkulAdres";
            txtOkulAdres.PasswordChar = '\0';
            txtOkulAdres.PrefixSuffixText = null;
            txtOkulAdres.ReadOnly = false;
            txtOkulAdres.RightToLeft = RightToLeft.No;
            txtOkulAdres.SelectedText = "";
            txtOkulAdres.SelectionLength = 0;
            txtOkulAdres.SelectionStart = 0;
            txtOkulAdres.ShortcutsEnabled = true;
            txtOkulAdres.Size = new Size(312, 48);
            txtOkulAdres.TabIndex = 2;
            txtOkulAdres.TabStop = false;
            txtOkulAdres.TextAlign = HorizontalAlignment.Left;
            txtOkulAdres.TrailingIcon = null;
            txtOkulAdres.UseSystemPasswordChar = false;
            txtOkulAdres.TextChanged += txtOkulAdres_TextChanged;
            // 
            // lstEvOneri
            // 
            lstEvOneri.BackColor = Color.White;
            lstEvOneri.BorderColor = Color.LightGray;
            lstEvOneri.Depth = 0;
            lstEvOneri.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            lstEvOneri.Location = new Point(17, 141);
            lstEvOneri.MouseState = MaterialSkin.MouseState.HOVER;
            lstEvOneri.Name = "lstEvOneri";
            lstEvOneri.SelectedIndex = -1;
            lstEvOneri.SelectedItem = null;
            lstEvOneri.Size = new Size(517, 139);
            lstEvOneri.TabIndex = 17;
            // 
            // lstOkulOneri
            // 
            lstOkulOneri.BackColor = Color.White;
            lstOkulOneri.BorderColor = Color.LightGray;
            lstOkulOneri.Depth = 0;
            lstOkulOneri.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            lstOkulOneri.Location = new Point(599, 141);
            lstOkulOneri.MouseState = MaterialSkin.MouseState.HOVER;
            lstOkulOneri.Name = "lstOkulOneri";
            lstOkulOneri.SelectedIndex = -1;
            lstOkulOneri.SelectedItem = null;
            lstOkulOneri.Size = new Size(557, 139);
            lstOkulOneri.TabIndex = 18;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(872, 579);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(125, 29);
            progressBar1.TabIndex = 19;
            // 
            // lblAyRehberli
            // 
            lblAyRehberli.AutoSize = true;
            lblAyRehberli.Location = new Point(1401, 240);
            lblAyRehberli.Name = "lblAyRehberli";
            lblAyRehberli.Size = new Size(50, 20);
            lblAyRehberli.TabIndex = 20;
            lblAyRehberli.Text = "label3";
            // 
            // lblYilRehberli
            // 
            lblYilRehberli.AutoSize = true;
            lblYilRehberli.Location = new Point(1401, 279);
            lblYilRehberli.Name = "lblYilRehberli";
            lblYilRehberli.Size = new Size(50, 20);
            lblYilRehberli.TabIndex = 21;
            lblYilRehberli.Text = "label4";
            // 
            // button3
            // 
            button3.Location = new Point(1664, 125);
            button3.Name = "button3";
            button3.Size = new Size(152, 92);
            button3.TabIndex = 22;
            button3.Text = "Öğrenci Listesi";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Crimson;
            button4.Location = new Point(1664, 75);
            button4.Name = "button4";
            button4.Size = new Size(152, 44);
            button4.TabIndex = 23;
            button4.Text = "Temizle";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // gMapControl1
            // 
            gMapControl1.Bearing = 0F;
            gMapControl1.CanDragMap = true;
            gMapControl1.EmptyTileColor = Color.Navy;
            gMapControl1.GrayScaleMode = false;
            gMapControl1.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            gMapControl1.LevelsKeepInMemory = 5;
            gMapControl1.Location = new Point(6, 323);
            gMapControl1.MarkersEnabled = true;
            gMapControl1.MaxZoom = 2;
            gMapControl1.MinZoom = 2;
            gMapControl1.MouseWheelZoomEnabled = true;
            gMapControl1.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            gMapControl1.Name = "gMapControl1";
            gMapControl1.NegativeMode = false;
            gMapControl1.PolygonsEnabled = true;
            gMapControl1.RetryLoadTile = 0;
            gMapControl1.RoutesEnabled = true;
            gMapControl1.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            gMapControl1.SelectedAreaFillColor = Color.FromArgb(33, 65, 105, 225);
            gMapControl1.ShowTileGridLines = false;
            gMapControl1.Size = new Size(1810, 476);
            gMapControl1.TabIndex = 24;
            gMapControl1.Zoom = 0D;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1848, 841);
            Controls.Add(gMapControl1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(lblYilRehberli);
            Controls.Add(lblAyRehberli);
            Controls.Add(progressBar1);
            Controls.Add(lstOkulOneri);
            Controls.Add(lstEvOneri);
            Controls.Add(txtOkulAdres);
            Controls.Add(txtEvAdres);
            Controls.Add(lblYillik);
            Controls.Add(lblAylik);
            Controls.Add(lblOkul);
            Controls.Add(lblOgrenci);
            Controls.Add(button2);
            Controls.Add(lblSonuc);
            Controls.Add(button1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label lblSonuc;
        private Button button2;
        private Label lblOgrenci;
        private Label lblOkul;
        private Label lblAylik;
        private Label lblYillik;
        private MaterialSkin.Controls.MaterialTextBox2 txtEvAdres;
        private MaterialSkin.Controls.MaterialTextBox2 txtOkulAdres;
        private MaterialSkin.Controls.MaterialListBox lstEvOneri;
        private MaterialSkin.Controls.MaterialListBox lstOkulOneri;
        private ProgressBar progressBar1;
        private Label lblAyRehberli;
        private Label lblYilRehberli;
        private Button button3;
        private Button button4;
        private GMap.NET.WindowsForms.GMapControl gMapControl1;
    }
}
