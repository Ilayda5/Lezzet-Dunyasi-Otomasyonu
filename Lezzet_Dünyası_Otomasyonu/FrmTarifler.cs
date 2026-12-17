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
    public partial class FrmTarifler : Form
    {
        public static List<string> favoriler = new List<string>();
        public FrmTarifler()
        {
            
            InitializeComponent();

            cmbKategori.Items.Clear();
           
            cmbKategori.Items.Add("Tüm Kategoriler");
            cmbKategori.Items.Add("Çorba");
            cmbKategori.Items.Add("Ana Yemek");
            cmbKategori.Items.Add("Tatlı");
            cmbKategori.Items.Add("İçecek");

            cmbKategori.SelectedIndex = 0;

            
            lstTarifler.Items.Clear();

            lstTarifler.Items.Add("Sebzeli Tavuk Çorbası");
            lstTarifler.Items.Add("Mercimek Çorbası");
            lstTarifler.Items.Add("Ezogelin Çorbası");
            lstTarifler.Items.Add("Erişteli Yeşil Mercimek Çorbası");
            lstTarifler.Items.Add("Tepsi Kebabı");
            lstTarifler.Items.Add("Tavuklu Mantarlı Sote");
            lstTarifler.Items.Add("Mantı");
            lstTarifler.Items.Add("İzmir Köfte");
            lstTarifler.Items.Add("Kaymaçina");
            lstTarifler.Items.Add("Künefe");
            lstTarifler.Items.Add("Sufle");
            lstTarifler.Items.Add("Baklava");
            lstTarifler.Items.Add("Şeftalili Limonlu Soğuk Çay");
            lstTarifler.Items.Add("Ayran");
            lstTarifler.Items.Add("Portakal Suyu");
            lstTarifler.Items.Add("Limonata");
        }

        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstTarifler.Items.Clear();

            string kategori = cmbKategori.Text;

            if (kategori == "Tüm Kategoriler")
            {

                lstTarifler.Items.Add("Sebzeli Tavuk Çorbası");
                lstTarifler.Items.Add("Mercimek Çorbası");
                lstTarifler.Items.Add("Ezogelin Çorbası");
                lstTarifler.Items.Add("Erişteli Yeşil Mercimek Çorbası");
                lstTarifler.Items.Add("Tepsi Kebabı");
                lstTarifler.Items.Add("Tavuklu Mantarlı Sote");
                lstTarifler.Items.Add("Mantı");
                lstTarifler.Items.Add("İzmir Köfte");
                lstTarifler.Items.Add("Kaymaçina");
                lstTarifler.Items.Add("Künefe");
                lstTarifler.Items.Add("Sufle");
                lstTarifler.Items.Add("Baklava");
                lstTarifler.Items.Add("Şeftalili Limonlu Soğuk Çay");
                lstTarifler.Items.Add("Ayran");
                lstTarifler.Items.Add("Portakal Suyu");
                lstTarifler.Items.Add("Limonata");
            }
            else if (kategori== "Çorba")
            {
                lstTarifler.Items.Add("Sebzeli Tavuk Çorbası");
                lstTarifler.Items.Add("Mercimek Çorbası");
                lstTarifler.Items.Add("Ezogelin Çorbası");
                lstTarifler.Items.Add("Erişteli Yeşil Mercimek Çorbası");
            }
            else if(kategori== "Ana Yemek")
            {
                lstTarifler.Items.Add("Tepsi Kebabı");
                lstTarifler.Items.Add("Tavuklu Mantarlı Sote");
                lstTarifler.Items.Add("Mantı");
                lstTarifler.Items.Add("İzmir Köfte");
            }
            else if(kategori=="Tatlı")
            {
                lstTarifler.Items.Add("Kaymaçina");
                lstTarifler.Items.Add("Künefe");
                lstTarifler.Items.Add("Sufle");
                lstTarifler.Items.Add("Baklava");
            }
            else if(kategori=="İçecek")
            {
                lstTarifler.Items.Add("Şeftalili Limonlu Soğuk Çay");
                lstTarifler.Items.Add("Ayran");
                lstTarifler.Items.Add("Portakal Suyu");
                lstTarifler.Items.Add("Limonata");
            }
            Listele();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            if (txtArama.Text.Trim() == "")
            {
                cmbKategori_SelectedIndexChanged(null, null);
                return;
            }

            lstTarifler.Items.Clear();
            string aranan = txtArama.Text;

            switch(aranan)
            {
                case "Sebzeli Tavuk Çorbası":
                    lstTarifler.Items.Add("Sebzeli Tavuk Çorbası");
                    break;

                case "Mercimek Çorbası":
                    lstTarifler.Items.Add("Mercimek Çorbası");
                    break;

                case "Ezogelin Çorbası":
                    lstTarifler.Items.Add("Ezogelin Çorbası");
                    break;

                case "Erişteli Yeşil Mercimek Çorbası":
                    lstTarifler.Items.Add("Erişteli Yeşil Mercimek Çorbası");
                    break;

                case "Tepsi Kebabı":
                    lstTarifler.Items.Add("Tepsi Kebabı");
                    break;

                case "Tavuklu Mantarlı Sote":
                    lstTarifler.Items.Add("Tavuklu Mantarlı Sote");
                    break;

                case "Mantı":
                    lstTarifler.Items.Add("Mantı");
                    break;

                case "İzmir Köfte":
                    lstTarifler.Items.Add("İzmir Köfte");
                    break;

                case "Kaymaçina":
                    lstTarifler.Items.Add("Kaymaçina");
                    break;

                case "Künefe":
                    lstTarifler.Items.Add("Künefe");
                    break;

                case "Sufle":
                    lstTarifler.Items.Add("Sufle");
                    break;

                case "Baklava":
                    lstTarifler.Items.Add("Baklava");
                    break;

                case "Şeftalili Limonlu Soğuk Çay":
                    lstTarifler.Items.Add("Şeftalili Limonlu Soğuk Çay");
                    break;

                case "Ayran":
                    lstTarifler.Items.Add("Ayran");
                    break;

                case "Portakal Suyu":
                    lstTarifler.Items.Add("Portakal Suyu");
                    break;

                case "Limonata":
                    lstTarifler.Items.Add("Limonata");
                    break;

                default:
                    bool bulundu = false;

                    foreach (Tarif t in Veri.Tarifler)
                    {
                        if (t.Ad.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0)
                        {
                            lstTarifler.Items.Add(t);
                            bulundu = true;
                        }
                    }

                    if (!bulundu)
                        MessageBox.Show("Aradığınız Tarif Bulunamadı");
                    break;

            }

           
        }

        private void lstTarifler_DoubleClick(object sender, EventArgs e)
        {
            if (lstTarifler.SelectedIndex != -1)
            {
                Tarif t = lstTarifler.SelectedItem as Tarif;

                if (t != null)
                {
                    
                    FrmTarifDetay detay = new FrmTarifDetay(t);
                    detay.ShowDialog();
                }
                else
                {
                    string secilenYemek = lstTarifler.SelectedItem.ToString();
                    FrmTarifDetay detay = new FrmTarifDetay(secilenYemek);
                    detay.ShowDialog();
                }
            }
        }

        private void btnDetay_Click(object sender, EventArgs e)
        {
            if (lstTarifler.SelectedIndex != -1)
            {
                Tarif t = lstTarifler.SelectedItem as Tarif;

                if (t != null)
                {
                    
                    FrmTarifDetay detay = new FrmTarifDetay(t);
                    detay.ShowDialog();
                }
                else
                {
                    
                    string secilenYemek = lstTarifler.SelectedItem.ToString();
                    FrmTarifDetay detay = new FrmTarifDetay(secilenYemek);
                    detay.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir yemek seçiniz");
            }
        }

        private void btnFavorile_Click(object sender, EventArgs e)
        {
            if (lstTarifler.SelectedIndex != -1 )
            {
                string yemek = lstTarifler.SelectedItem.ToString();
                
                if (!favoriler.Contains(yemek))
                {
                    favoriler.Add(yemek);
                    MessageBox.Show("Seçtiğiniz tarif favorilerinize eklendi");
                }
                else
                {
                    MessageBox.Show("Seçili tarif zaten favorilerinizde");
                }
            }
            else
            {
                MessageBox.Show("Bir tarif seçmediniz");
            }
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnYeniTarif_Click(object sender, EventArgs e)
        {
          int onceki = Veri.Tarifler.Count;

            FrmTarifEkle frm = new FrmTarifEkle();
            frm.ShowDialog();

            for (int i = onceki; i < Veri.Tarifler.Count; i++)
                lstTarifler.Items.Add(Veri.Tarifler[i]);
        }

        private void FrmTarifler_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            string kat = cmbKategori.Text;
            string ara = txtArama.Text.Trim();

            foreach (Tarif t in Veri.Tarifler)
            {
                bool katUygun = kat == "Tüm Kategoriler" || kat == "" || t.Kategori == kat;
                bool araUygun = t.Ad.IndexOf(ara, StringComparison.CurrentCultureIgnoreCase) >= 0;

                if (katUygun && araUygun)
                    lstTarifler.Items.Add(t);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {

        }

        private void btnYeniTarifIcon_Click(object sender, EventArgs e)
        {
            FrmTarifEkle frm = new FrmTarifEkle();
            frm.ShowDialog();
        }

        private void btnDetaylarıGörIcon_Click(object sender, EventArgs e)
        {
            if (lstTarifler.SelectedItem != null)
            {
                string yemekAdi = lstTarifler.SelectedItem.ToString();

                FrmTarifDetay frm = new FrmTarifDetay(yemekAdi);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Lütfen önce bir yemek seçiniz.");
            }
        }

        private void btnFavorileIcon_Click(object sender, EventArgs e)
        {
            if (lstTarifler.SelectedIndex != -1)
            {
                string yemek = lstTarifler.SelectedItem.ToString();

                if (!favoriler.Contains(yemek))
                {
                    favoriler.Add(yemek);
                    MessageBox.Show("Seçtiğiniz tarif favorilerinize eklendi");
                }
                else
                {
                    MessageBox.Show("Seçili tarif zaten favorilerinizde");
                }
            }
            else
            {
                MessageBox.Show("Bir tarif seçmediniz");
            }
        }

        private void btnSilIcon_Click(object sender, EventArgs e)
        {
            if (lstTarifler.SelectedItem != null)
            {
                lstTarifler.Items.Remove(lstTarifler.SelectedItem);
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir tarif seçiniz.");
            }
        }

        private void btnAnaSayfaIcon_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAraIcon_Click(object sender, EventArgs e)
        {
            if (txtArama.Text.Trim() == "")
            {
                cmbKategori_SelectedIndexChanged(null, null);
                return;
            }

            lstTarifler.Items.Clear();
            string aranan = txtArama.Text;

            switch (aranan)
            {
                case "Sebzeli Tavuk Çorbası":
                    lstTarifler.Items.Add("Sebzeli Tavuk Çorbası");
                    break;

                case "Mercimek Çorbası":
                    lstTarifler.Items.Add("Mercimek Çorbası");
                    break;

                case "Ezogelin Çorbası":
                    lstTarifler.Items.Add("Ezogelin Çorbası");
                    break;

                case "Erişteli Yeşil Mercimek Çorbası":
                    lstTarifler.Items.Add("Erişteli Yeşil Mercimek Çorbası");
                    break;

                case "Tepsi Kebabı":
                    lstTarifler.Items.Add("Tepsi Kebabı");
                    break;

                case "Tavuklu Mantarlı Sote":
                    lstTarifler.Items.Add("Tavuklu Mantarlı Sote");
                    break;

                case "Mantı":
                    lstTarifler.Items.Add("Mantı");
                    break;

                case "İzmir Köfte":
                    lstTarifler.Items.Add("İzmir Köfte");
                    break;

                case "Kaymaçina":
                    lstTarifler.Items.Add("Kaymaçina");
                    break;

                case "Künefe":
                    lstTarifler.Items.Add("Künefe");
                    break;

                case "Sufle":
                    lstTarifler.Items.Add("Sufle");
                    break;

                case "Baklava":
                    lstTarifler.Items.Add("Baklava");
                    break;

                case "Şeftalili Limonlu Soğuk Çay":
                    lstTarifler.Items.Add("Şeftalili Limonlu Soğuk Çay");
                    break;

                case "Ayran":
                    lstTarifler.Items.Add("Ayran");
                    break;

                case "Portakal Suyu":
                    lstTarifler.Items.Add("Portakal Suyu");
                    break;

                case "Limonata":
                    lstTarifler.Items.Add("Limonata");
                    break;

                default:
                    bool bulundu = false;

                    foreach (Tarif t in Veri.Tarifler)
                    {
                        if (t.Ad.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0)
                        {
                            lstTarifler.Items.Add(t);
                            bulundu = true;
                        }
                    }

                    if (!bulundu)
                        MessageBox.Show("Aradığınız Tarif Bulunamadı");
                    break;

            }
        }
    }
}
