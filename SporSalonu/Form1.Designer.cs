namespace SporSalonu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblAdBaslik = new Label();
            txtAd = new TextBox();
            lblPaketBaslik = new Label();
            cboPaket = new ComboBox();
            lblPaketBilgi = new Label();
            lblAyBaslik = new Label();
            txtAy = new TextBox();
            lblTipBaslik = new Label();
            rdbTam = new RadioButton();
            rdbOgrenci = new RadioButton();
            lblEkstraBaslik = new Label();
            chkPT = new CheckBox();
            chkHavuz = new CheckBox();
            chkDolap = new CheckBox();
            btnHesapla = new Button();
            btnKaydet = new Button();
            lblToplam = new Label();
            lblDetay = new Label();
            lblListeBaslik = new Label();
            lstUyeler = new ListBox();
            SuspendLayout();
            // 
            // lblAdBaslik
            // 
            lblAdBaslik.AutoSize = true;
            lblAdBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAdBaslik.ForeColor = Color.FromArgb(30, 41, 59);
            lblAdBaslik.Location = new Point(30, 28);
            lblAdBaslik.Text = "Üye adı";
            lblAdBaslik.Name = "lblAdBaslik";
            lblAdBaslik.TabIndex = 0;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(30, 48);
            txtAd.Size = new Size(260, 23);
            txtAd.Name = "txtAd";
            txtAd.TabIndex = 1;
            // 
            // lblPaketBaslik
            // 
            lblPaketBaslik.AutoSize = true;
            lblPaketBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPaketBaslik.ForeColor = Color.FromArgb(30, 41, 59);
            lblPaketBaslik.Location = new Point(30, 86);
            lblPaketBaslik.Text = "Paket";
            lblPaketBaslik.Name = "lblPaketBaslik";
            lblPaketBaslik.TabIndex = 2;
            // 
            // cboPaket
            // 
            cboPaket.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPaket.Items.AddRange(new object[] { "Standart", "Gold", "Premium" });
            cboPaket.Location = new Point(30, 106);
            cboPaket.Size = new Size(260, 23);
            cboPaket.Name = "cboPaket";
            cboPaket.TabIndex = 3;
            cboPaket.SelectedIndexChanged += cboPaket_SelectedIndexChanged;
            // 
            // lblPaketBilgi
            // 
            lblPaketBilgi.ForeColor = Color.FromArgb(100, 116, 139);
            lblPaketBilgi.Location = new Point(30, 133);
            lblPaketBilgi.Size = new Size(260, 20);
            lblPaketBilgi.Text = "";
            lblPaketBilgi.Visible = false;
            lblPaketBilgi.Name = "lblPaketBilgi";
            lblPaketBilgi.TabIndex = 4;
            // 
            // lblAyBaslik
            // 
            lblAyBaslik.AutoSize = true;
            lblAyBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAyBaslik.ForeColor = Color.FromArgb(30, 41, 59);
            lblAyBaslik.Location = new Point(30, 162);
            lblAyBaslik.Text = "Süre (ay)";
            lblAyBaslik.Name = "lblAyBaslik";
            lblAyBaslik.TabIndex = 5;
            // 
            // txtAy
            // 
            txtAy.Location = new Point(30, 182);
            txtAy.Size = new Size(260, 23);
            txtAy.Name = "txtAy";
            txtAy.TabIndex = 6;
            // 
            // lblTipBaslik
            // 
            lblTipBaslik.AutoSize = true;
            lblTipBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTipBaslik.ForeColor = Color.FromArgb(30, 41, 59);
            lblTipBaslik.Location = new Point(30, 220);
            lblTipBaslik.Text = "Üyelik tipi";
            lblTipBaslik.Name = "lblTipBaslik";
            lblTipBaslik.TabIndex = 7;
            // 
            // rdbTam
            // 
            rdbTam.AutoSize = true;
            rdbTam.Location = new Point(30, 242);
            rdbTam.Text = "Tam";
            rdbTam.Name = "rdbTam";
            rdbTam.TabIndex = 8;
            // 
            // rdbOgrenci
            // 
            rdbOgrenci.AutoSize = true;
            rdbOgrenci.Location = new Point(150, 242);
            rdbOgrenci.Text = "Öğrenci (%20)";
            rdbOgrenci.Name = "rdbOgrenci";
            rdbOgrenci.TabIndex = 9;
            // 
            // lblEkstraBaslik
            // 
            lblEkstraBaslik.AutoSize = true;
            lblEkstraBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEkstraBaslik.ForeColor = Color.FromArgb(30, 41, 59);
            lblEkstraBaslik.Location = new Point(30, 278);
            lblEkstraBaslik.Text = "Ekstralar";
            lblEkstraBaslik.Name = "lblEkstraBaslik";
            lblEkstraBaslik.TabIndex = 10;
            // 
            // chkPT
            // 
            chkPT.AutoSize = true;
            chkPT.Location = new Point(30, 300);
            chkPT.Text = "Kişisel antrenör (+1.000 TL/ay)";
            chkPT.Name = "chkPT";
            chkPT.TabIndex = 11;
            // 
            // chkHavuz
            // 
            chkHavuz.AutoSize = true;
            chkHavuz.Location = new Point(30, 325);
            chkHavuz.Text = "Havuz (+400 TL/ay)";
            chkHavuz.Name = "chkHavuz";
            chkHavuz.TabIndex = 12;
            // 
            // chkDolap
            // 
            chkDolap.AutoSize = true;
            chkDolap.Location = new Point(30, 350);
            chkDolap.Text = "Kişisel dolap (+100 TL/ay)";
            chkDolap.Name = "chkDolap";
            chkDolap.TabIndex = 13;
            // 
            // btnHesapla
            // 
            btnHesapla.BackColor = Color.FromArgb(234, 88, 12);
            btnHesapla.FlatAppearance.BorderSize = 0;
            btnHesapla.FlatStyle = FlatStyle.Flat;
            btnHesapla.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnHesapla.ForeColor = Color.White;
            btnHesapla.Location = new Point(30, 392);
            btnHesapla.Size = new Size(125, 38);
            btnHesapla.Text = "Hesapla";
            btnHesapla.UseVisualStyleBackColor = false;
            btnHesapla.Name = "btnHesapla";
            btnHesapla.TabIndex = 14;
            btnHesapla.Click += btnHesapla_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(30, 41, 59);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(165, 392);
            btnKaydet.Size = new Size(125, 38);
            btnKaydet.Text = "Üyeyi kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Enabled = false;
            btnKaydet.Name = "btnKaydet";
            btnKaydet.TabIndex = 15;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // lblToplam
            // 
            lblToplam.BackColor = Color.SlateGray;
            lblToplam.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblToplam.ForeColor = Color.White;
            lblToplam.Location = new Point(340, 40);
            lblToplam.Size = new Size(440, 72);
            lblToplam.Text = "0 TL";
            lblToplam.TextAlign = ContentAlignment.MiddleCenter;
            lblToplam.Visible = false;
            lblToplam.Name = "lblToplam";
            lblToplam.TabIndex = 16;
            // 
            // lblDetay
            // 
            lblDetay.Font = new Font("Segoe UI", 9.75F);
            lblDetay.ForeColor = Color.FromArgb(30, 41, 59);
            lblDetay.Location = new Point(340, 118);
            lblDetay.Size = new Size(440, 26);
            lblDetay.Text = "";
            lblDetay.TextAlign = ContentAlignment.MiddleCenter;
            lblDetay.Visible = false;
            lblDetay.Name = "lblDetay";
            lblDetay.TabIndex = 17;
            // 
            // lblListeBaslik
            // 
            lblListeBaslik.AutoSize = true;
            lblListeBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblListeBaslik.ForeColor = Color.FromArgb(30, 41, 59);
            lblListeBaslik.Location = new Point(340, 162);
            lblListeBaslik.Text = "Kayıtlı üyeler";
            lblListeBaslik.Name = "lblListeBaslik";
            lblListeBaslik.TabIndex = 18;
            // 
            // lstUyeler
            // 
            lstUyeler.BorderStyle = BorderStyle.FixedSingle;
            lstUyeler.ForeColor = Color.FromArgb(30, 41, 59);
            lstUyeler.Location = new Point(340, 182);
            lstUyeler.Size = new Size(440, 244);
            lstUyeler.Name = "lstUyeler";
            lstUyeler.TabIndex = 19;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(812, 456);
            Controls.Add(lstUyeler);
            Controls.Add(lblListeBaslik);
            Controls.Add(lblDetay);
            Controls.Add(lblToplam);
            Controls.Add(btnKaydet);
            Controls.Add(btnHesapla);
            Controls.Add(chkDolap);
            Controls.Add(chkHavuz);
            Controls.Add(chkPT);
            Controls.Add(lblEkstraBaslik);
            Controls.Add(rdbOgrenci);
            Controls.Add(rdbTam);
            Controls.Add(lblTipBaslik);
            Controls.Add(txtAy);
            Controls.Add(lblAyBaslik);
            Controls.Add(lblPaketBilgi);
            Controls.Add(cboPaket);
            Controls.Add(lblPaketBaslik);
            Controls.Add(txtAd);
            Controls.Add(lblAdBaslik);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Spor Salonu Üyelik Paneli";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAdBaslik;
        private TextBox txtAd;
        private Label lblPaketBaslik;
        private ComboBox cboPaket;
        private Label lblPaketBilgi;
        private Label lblAyBaslik;
        private TextBox txtAy;
        private Label lblTipBaslik;
        private RadioButton rdbTam;
        private RadioButton rdbOgrenci;
        private Label lblEkstraBaslik;
        private CheckBox chkPT;
        private CheckBox chkHavuz;
        private CheckBox chkDolap;
        private Button btnHesapla;
        private Button btnKaydet;
        private Label lblToplam;
        private Label lblDetay;
        private Label lblListeBaslik;
        private ListBox lstUyeler;
    }
}
