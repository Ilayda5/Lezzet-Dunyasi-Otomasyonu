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
    public partial class FrmAnaSayfa : Form
    {
        public FrmAnaSayfa()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnFavoriler_Click(object sender, EventArgs e)
        {
            FrmFavoriler frm = new FrmFavoriler();
            frm.ShowDialog();
        }

        private void btnTarifler_Click(object sender, EventArgs e)
        {
            FrmTarifler frm = new FrmTarifler();
            frm.ShowDialog();
        }

        private void btnTarifEkle_Click(object sender, EventArgs e)
        {
            FrmTarifEkle frm = new FrmTarifEkle();
            frm.ShowDialog();
        }

        private void btnTarifBul_Click(object sender, EventArgs e)
        {
            FrmTarifBul frm = new FrmTarifBul();
            frm.ShowDialog();
        }

        private void FrmAnaSayfa_Load(object sender, EventArgs e)
        {

        }

        private void btnTariflerYeni_Click(object sender, EventArgs e)
        {
            FrmTarifler frm = new FrmTarifler();
            frm.ShowDialog();
        }

        private void btnTarifBulYeni_Click(object sender, EventArgs e)
        {
            FrmTarifBul frm = new FrmTarifBul();
            frm.ShowDialog();
        }

        private void btnTarifEkleYeni_Click(object sender, EventArgs e)
        {
            FrmTarifEkle frm = new FrmTarifEkle();
            frm.ShowDialog();
        }

        private void btnFavorilerYeni_Click(object sender, EventArgs e)
        {
            FrmFavoriler frm = new FrmFavoriler();
            frm.ShowDialog();
        }

        private void btnCıkısYeni_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAnaSayfaYeni_Click(object sender, EventArgs e)
        {
            pnlIcerik.Visible = true;
        }
    }
}
