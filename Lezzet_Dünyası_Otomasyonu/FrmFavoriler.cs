using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lezzet_dünyasi_otomasyonu
{
    public partial class FrmFavoriler : Form
    {
        public FrmFavoriler()
        {
            InitializeComponent();
        }
        private void FrmFavoriler_Load_1(object sender, EventArgs e)
        {

            lstFavoriler.Items.Clear();

            foreach (string yemek in FrmTarifler.favoriler)
            {
                lstFavoriler.Items.Add(yemek);
            }
            FavoriSayiGuncelle();
        }
        private void lstFavoriler_DoubleClick(object sender, EventArgs e)
        {
            if (lstFavoriler.SelectedIndex != -1)
            {
                string secilenYemek = lstFavoriler.SelectedItem.ToString();
                FrmTarifDetay detay = new FrmTarifDetay(secilenYemek);
                detay.ShowDialog();
            }
        }

        private void btnKaldir_Click_1(object sender, EventArgs e)
        {
            if (lstFavoriler.SelectedIndex != -1)
            {
                string yemek = lstFavoriler.SelectedItem.ToString();
                FrmTarifler.favoriler.Remove(yemek);
                lstFavoriler.Items.Remove(yemek);
                FavoriSayiGuncelle();
                MessageBox.Show("Seçilen tarif favorilerinizden kaldırıldı");
            }
            else
            {
                MessageBox.Show("Bir tarif seçmediniz");
            }
        }
        private void FavoriSayiGuncelle()
        {
            lblFavoriSayi.Text = "Favori Tarif Sayınız:" + FrmTarifler.favoriler.Count;
        }

        private void btnAnaSayfaIcon_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
