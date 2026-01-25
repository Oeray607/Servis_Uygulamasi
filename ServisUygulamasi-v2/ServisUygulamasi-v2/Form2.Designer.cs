namespace ServisUygulamasi
{
    partial class Form2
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
            button1 = new Button();
            numMesafe = new NumericUpDown();
            button2 = new Button();
            label1 = new Label();
            groupBox1 = new GroupBox();
            lblYilRehberli = new Label();
            lblAyRehberli = new Label();
            lblYillik = new Label();
            lblAylik = new Label();
            ((System.ComponentModel.ISupportInitialize)numMesafe).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.CornflowerBlue;
            button1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.Location = new Point(12, 184);
            button1.Name = "button1";
            button1.Size = new Size(303, 98);
            button1.TabIndex = 0;
            button1.Text = "Hesapla";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // numMesafe
            // 
            numMesafe.Location = new Point(67, 113);
            numMesafe.Name = "numMesafe";
            numMesafe.Size = new Size(196, 27);
            numMesafe.TabIndex = 4;
            numMesafe.KeyDown += numMesafe_KeyDown;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.Location = new Point(12, 309);
            button2.Name = "button2";
            button2.Size = new Size(303, 40);
            button2.TabIndex = 24;
            button2.Text = "Temizle";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(3, 63);
            label1.Name = "label1";
            label1.Size = new Size(289, 23);
            label1.TabIndex = 25;
            label1.Text = "Km'yi girerek fiyat bilgisi alabilirsiniz.";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblYilRehberli);
            groupBox1.Controls.Add(lblAyRehberli);
            groupBox1.Controls.Add(lblYillik);
            groupBox1.Controls.Add(lblAylik);
            groupBox1.Location = new Point(12, 369);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(303, 203);
            groupBox1.TabIndex = 26;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // lblYilRehberli
            // 
            lblYilRehberli.AutoSize = true;
            lblYilRehberli.Location = new Point(18, 153);
            lblYilRehberli.Name = "lblYilRehberli";
            lblYilRehberli.Size = new Size(50, 20);
            lblYilRehberli.TabIndex = 27;
            lblYilRehberli.Text = "label4";
            // 
            // lblAyRehberli
            // 
            lblAyRehberli.AutoSize = true;
            lblAyRehberli.Location = new Point(18, 113);
            lblAyRehberli.Name = "lblAyRehberli";
            lblAyRehberli.Size = new Size(50, 20);
            lblAyRehberli.TabIndex = 26;
            lblAyRehberli.Text = "label3";
            // 
            // lblYillik
            // 
            lblYillik.AutoSize = true;
            lblYillik.Location = new Point(18, 73);
            lblYillik.Name = "lblYillik";
            lblYillik.Size = new Size(50, 20);
            lblYillik.TabIndex = 25;
            lblYillik.Text = "label2";
            // 
            // lblAylik
            // 
            lblAylik.AutoSize = true;
            lblAylik.Location = new Point(18, 33);
            lblAylik.Name = "lblAylik";
            lblAylik.Size = new Size(50, 20);
            lblAylik.TabIndex = 24;
            lblAylik.Text = "label1";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(327, 584);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(numMesafe);
            Controls.Add(button1);
            Name = "Form2";
            ((System.ComponentModel.ISupportInitialize)numMesafe).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private NumericUpDown numMesafe;
        private Button button2;
        private Label label1;
        private GroupBox groupBox1;
        private Label lblYilRehberli;
        private Label lblAyRehberli;
        private Label lblYillik;
        private Label lblAylik;
    }
}