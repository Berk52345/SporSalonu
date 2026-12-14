namespace SporSalonu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void cboPaket_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cboPaket.SelectedIndex)
            {
                case 0:
                    lblPaketBilgi.Text = "Fitness alanı, 07:00 - 22:00 arası";
                    chkHavuz.Checked = false;
                    chkHavuz.Enabled = false;
                    break;
                case 1:
                    lblPaketBilgi.Text = "Fitness + grup dersleri, 7/24 giriş";
                    chkHavuz.Enabled = true;
                    break;
                case 2:
                    lblPaketBilgi.Text = "Tüm alanlar 7/24, havuz pakete dahil";
                    chkHavuz.Checked = true;
                    chkHavuz.Enabled = false;
                    break;
            }

            lblPaketBilgi.Visible = true;
            btnKaydet.Enabled = false;
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            if (txtAd.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen üyenin adını giriniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboPaket.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir paket seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int ay = Convert.ToInt32(txtAy.Text);
                if (ay < 1 || ay > 24)
                {
                    MessageBox.Show("Üyelik süresi 1 ile 24 ay arasında olmalıdır!", "Mantıksal Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double aylik = 0;

                switch (cboPaket.SelectedIndex)
                {
                    case 0:
                        aylik = 900;
                        lblToplam.BackColor = Color.SlateGray;
                        break;
                    case 1:
                        aylik = 1300;
                        lblToplam.BackColor = Color.DarkGoldenrod;
                        break;
                    case 2:
                        aylik = 1800;
                        lblToplam.BackColor = Color.Indigo;
                        break;
                }

                if (chkPT.Checked)
                {
                    aylik = aylik + 1000;
                }

                if (chkHavuz.Checked && cboPaket.SelectedIndex == 1)
                {
                    aylik = aylik + 400;
                }

                if (chkDolap.Checked)
                {
                    aylik = aylik + 100;
                }

                int indirim = 0;

                if (ay >= 12)
                {
                    indirim = 15;
                }
                else if (ay >= 6)
                {
                    indirim = 10;
                }

                if (rdbOgrenci.Checked)
                {
                    indirim = indirim + 20;
                }
                else if (!rdbTam.Checked)
                {
                    MessageBox.Show("Lütfen üyelik tipini seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double toplam = aylik * ay * (100 - indirim) / 100;

                lblToplam.Text = toplam.ToString("N2") + " TL";
                lblDetay.Text = "Aylık " + aylik.ToString("N0") + " TL × " + ay + " ay  ·  İndirim: %" + indirim;
                lblToplam.Visible = true;
                lblDetay.Visible = true;
                btnKaydet.Enabled = true;
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen süre alanına sadece rakam giriniz!", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string saat = DateTime.Now.ToShortTimeString();
            lstUyeler.Items.Add(saat + " - " + txtAd.Text + " - " + cboPaket.Text + " - " + lblToplam.Text);
            MessageBox.Show(txtAd.Text + " kaydedildi!", "Yeni Üye", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnKaydet.Enabled = false;
        }
    }
}
