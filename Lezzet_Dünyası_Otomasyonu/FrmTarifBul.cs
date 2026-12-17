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
    public partial class FrmTarifBul : Form
    {
        Dictionary<string, string[]> hazirTarifler = new Dictionary<string, string[]>
{
    { "Sebzeli Tavuk Çorbası", new string[] { "Tavuk Eti", "Soğan", "Havuç", "Patates", "Biber", "Sarımsak", "Un", "Şehriye", "Zeytinyağı", "Tuz", "Karabiber" } },
    { "Mercimek Çorbası", new string[] { "Mercimek", "Soğan", "Un", "Havuç", "Salça", "Tuz", "Karabiber", "Tereyağ", "Pul Biber" } },
    { "Ezogelin Çorbası", new string[] { "Mercimek", "Salça", "Tereyağ", "Bulgur", "Pirinç", "Soğan", "Sarımsak", "Nane", "Pul Biber", "Tuz" } },
    { "Erişteli Yeşil Mercimek Çorbası", new string[] { "Mercimek", "Erişte", "Soğan", "Salça", "Tuz", "Pul Biber", "Nane" } },
    { "Tepsi Kebabı", new string[] { "Kıyma", "Soğan", "Biber", "Sarımsak", "Maydanoz", "Tuz", "Karabiber", "Pul Biber", "Domates", "Salça" } },
    { "Tavuklu Mantarlı Sote", new string[] { "Tavuk Eti", "Kekik", "Soğan", "Sarımsak", "Biber", "Salça", "Domates", "Şeker", "Mantar", "Tuz", "Karabiber" } },
    { "Mantı", new string[] { "Un", "Yumurta", "Tuz", "Kıyma", "Soğan", "Karabiber", "Pul Biber", "Yoğurt", "Sarımsak", "Tereyağ", "Salça", "Nane" } },
    { "İzmir Köfte", new string[] { "Kıyma", "Soğan", "Yumurta", "Galeta Unu", "Tuz", "Karabiber", "Patates", "Biber", "Domates", "Salça" } },
    { "Kaymaçina", new string[] { "Süt", "Yumurta", "Şeker", "Vanilya" } },
    { "Künefe", new string[] { "Tereyağ", "Peynir", "Şeker", "Limon", "Fıstık" } },
    { "Sufle", new string[] { "Yumurta", "Çikolata", "Tereyağ", "Şeker", "Un", "Vanilya", "Tuz" } },
    { "Baklava", new string[] { "Un", "Yumurta", "Süt", "Sirke", "Tuz", "Fıstık", "Tereyağ", "Nişasta", "Şeker", "Limon" } },
    { "Şeftalili Limonlu Soğuk Çay", new string[] { "Şeftali", "Çay", "Şeker", "Limon", "Nane" } },
    { "Ayran", new string[] { "Yoğurt", "Tuz" } },
    { "Portakal Suyu", new string[] { "Portakal", "Limon" } },
    { "Limonata", new string[] { "Limon", "Şeker", "Nane", "Portakal" } }};

        public FrmTarifBul()
        {
            InitializeComponent();
        }

        private void FrmTarifBul_Load(object sender, EventArgs e)
        {

        }

        private void MalzemeSec_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            if (btn.BackColor == Color.LightGreen)
                btn.BackColor = Color.White;
            else
                btn.BackColor = Color.LightGreen;
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
        private void SecilenleriTopla(Control kap, List<string> liste)
        {
            foreach (Control c in kap.Controls)
            {
                if (c is Button b && b.BackColor == Color.LightGreen)
                    liste.Add(b.Text.Trim());

                if (c.HasChildren)
                    SecilenleriTopla(c, liste);
            }
        }

       
        private bool HepsiVarMi(List<string> secilenler, string[] malzemeler)
        {
            foreach (string s in secilenler)
            {
                bool var = false;

                foreach (string m in malzemeler)
                {
                    if (string.Equals(m.Trim(), s, StringComparison.CurrentCultureIgnoreCase))
                        var = true;
                }

                if (!var)
                    return false;
            }
            return true;
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            List<string> secilenler = new List<string>();
            SecilenleriTopla(this, secilenler);

            if (secilenler.Count == 0)
            {
                MessageBox.Show("En az bir malzeme seçin!");
                return;
            }

            lstTarifler.Items.Clear();

            
            foreach (var tarif in hazirTarifler)
            {
                if (HepsiVarMi(secilenler, tarif.Value))
                    lstTarifler.Items.Add(tarif.Key);
            }

            
            foreach (Tarif t in Veri.Tarifler)
            {
                if (HepsiVarMi(secilenler, t.Malzemeler.ToArray()))
                    lstTarifler.Items.Add(t);
            }

            if (lstTarifler.Items.Count == 0)
                MessageBox.Show("Bu malzemelerle yapılabilecek tarif bulunamadı.");
        }

        private void btnDetay_Click(object sender, EventArgs e)
        {
            if (lstTarifler.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir yemek seçiniz");
                return;
            }

            Tarif t = lstTarifler.SelectedItem as Tarif;
            FrmTarifDetay detay;

            if (t != null)
            {
               
                detay = new FrmTarifDetay(t);
            }
            else
            {
               
                detay = new FrmTarifDetay(lstTarifler.SelectedItem.ToString());
            }

            detay.ShowDialog();
        }

        private void btnAraIcon_Click(object sender, EventArgs e)
        {
            List<string> secilenler = new List<string>();
            SecilenleriTopla(this, secilenler);

            if (secilenler.Count == 0)
            {
                MessageBox.Show("En az bir malzeme seçin!");
                return;
            }

            lstTarifler.Items.Clear();


            foreach (var tarif in hazirTarifler)
            {
                if (HepsiVarMi(secilenler, tarif.Value))
                    lstTarifler.Items.Add(tarif.Key);
            }


            foreach (Tarif t in Veri.Tarifler)
            {
                if (HepsiVarMi(secilenler, t.Malzemeler.ToArray()))
                    lstTarifler.Items.Add(t);
            }

            if (lstTarifler.Items.Count == 0)
                MessageBox.Show("Bu malzemelerle yapılabilecek tarif bulunamadı.");
        }

        private void btnDetayIcon_Click(object sender, EventArgs e)
        {
            if (lstTarifler.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir yemek seçiniz");
                return;
            }

            Tarif t = lstTarifler.SelectedItem as Tarif;
            FrmTarifDetay detay;

            if (t != null)
            {

                detay = new FrmTarifDetay(t);
            }
            else
            {

                detay = new FrmTarifDetay(lstTarifler.SelectedItem.ToString());
            }

            detay.ShowDialog();
        }

        private void btnAnaSayfaIcon_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
