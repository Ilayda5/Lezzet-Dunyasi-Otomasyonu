using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lezzet_dünyasi_otomasyonu
{
    public partial class FrmTarifEkle : Form
    {
        public FrmTarifEkle()
        {
            InitializeComponent();
        }

        private void FrmTarifEkle_Load(object sender, EventArgs e)
        {
            CmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;

            CmbKategori.Items.Clear();
            CmbKategori.Items.Add("Çorba");
            CmbKategori.Items.Add("Ana Yemek");
            CmbKategori.Items.Add("Tatlı");
            CmbKategori.Items.Add("İçecek");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void MalzemeSec_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            if (btn.BackColor == Color.LightGreen)
            {
                btn.BackColor = Color.White;
            }
            else
            {
                btn.BackColor = Color.LightGreen;
            }
        }

        private void picAsama1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picAsama1.Image = Image.FromFile(ofd.FileName);
                    picAsama1.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void picAsama2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picAsama2.Image = Image.FromFile(ofd.FileName);
                    picAsama2.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void picAsama3_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picAsama3.Image = Image.FromFile(ofd.FileName);
                    picAsama3.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }





        private void TarifiKaydet_Click(object sender, EventArgs e)
        {
            if (txtYemekAdi.Text.Trim() == "")
            {
                MessageBox.Show("Yemek adını yazın!");
                return;
            }
            if (CmbKategori.SelectedIndex == -1)
            {
                MessageBox.Show("Kategori seçin!");
                return;
            }

            Tarif t = new Tarif();
            t.Ad = txtYemekAdi.Text.Trim();
            t.Kategori = CmbKategori.Text;
            t.Sure = txtSure.Text.Trim();
            t.Kisi = txtKisiSayi.Text.Trim();
            t.Kalori = txtKalori.Text.Trim();
            t.Hazirlanis = txtHazirlanis.Text;
            t.Asama1 = picAsama1.Image;
            t.Asama2 = picAsama2.Image;
            t.Asama3 = picAsama3.Image;

            MalzemeleriTopla(this, t);   

            Veri.Tarifler.Add(t);        
            MessageBox.Show("Tarif kaydedildi!");
            Temizle();
        }

      
        private void MalzemeleriTopla(Control kap, Tarif t)
        {
            foreach (Control c in kap.Controls)
            {
                if (c is Button b && b.BackColor == Color.LightGreen)
                    t.Malzemeler.Add(b.Text.Trim());

                if (c.HasChildren)
                    MalzemeleriTopla(c, t);
            }
        }

        
        private void Temizle()
        {
            txtYemekAdi.Clear();
            txtSure.Clear();
            txtKisiSayi.Clear();
            txtKalori.Clear();
            txtHazirlanis.Clear();
            CmbKategori.SelectedIndex = -1;

            picAsama1.Image = null;   
            picAsama2.Image = null;
            picAsama3.Image = null;

            SifirlaMalzemeler(this);
        }

        private void SifirlaMalzemeler(Control kap)
        {
            foreach (Control c in kap.Controls)
            {
                if (c is Button b && b.BackColor == Color.LightGreen)
                    b.BackColor = Color.White;

                if (c.HasChildren)
                    SifirlaMalzemeler(c);
            }
        }

        private void CmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAnaSayfaIcon_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTarifiKaydetIcon_Click(object sender, EventArgs e)
        {
            if (txtYemekAdi.Text.Trim() == "")
            {
                MessageBox.Show("Yemek adını yazın!");
                return;
            }
            if (CmbKategori.SelectedIndex == -1)
            {
                MessageBox.Show("Kategori seçin!");
                return;
            }

            Tarif t = new Tarif();
            t.Ad = txtYemekAdi.Text.Trim();
            t.Kategori = CmbKategori.Text;
            t.Sure = txtSure.Text.Trim();
            t.Kisi = txtKisiSayi.Text.Trim();
            t.Kalori = txtKalori.Text.Trim();
            t.Hazirlanis = txtHazirlanis.Text;
            t.Asama1 = picAsama1.Image;
            t.Asama2 = picAsama2.Image;
            t.Asama3 = picAsama3.Image;

            MalzemeleriTopla(this, t);

            Veri.Tarifler.Add(t);
            MessageBox.Show("Tarif kaydedildi!");
            Temizle();
        }
    }
}
