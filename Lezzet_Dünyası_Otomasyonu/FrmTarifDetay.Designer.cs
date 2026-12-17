namespace Lezzet_dünyasi_otomasyonu
{
    partial class FrmTarifDetay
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
            this.lblYemekAdi = new System.Windows.Forms.Label();
            this.lblMalzemeler = new System.Windows.Forms.Label();
            this.txtMalzemeler = new System.Windows.Forms.TextBox();
            this.lblHazirlanis = new System.Windows.Forms.Label();
            this.txtHazirlanis = new System.Windows.Forms.TextBox();
            this.lblHazirlikSuresi = new System.Windows.Forms.Label();
            this.lblKisiSayisi = new System.Windows.Forms.Label();
            this.lblKalori = new System.Windows.Forms.Label();
            this.picAsama1 = new System.Windows.Forms.PictureBox();
            this.picAsama2 = new System.Windows.Forms.PictureBox();
            this.picAsama3 = new System.Windows.Forms.PictureBox();
            this.txtSure = new System.Windows.Forms.TextBox();
            this.txtKisiSayi = new System.Windows.Forms.TextBox();
            this.txtKalori = new System.Windows.Forms.TextBox();
            this.btnGeriDönIcon = new FontAwesome.Sharp.IconButton();
            ((System.ComponentModel.ISupportInitialize)(this.picAsama1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAsama2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAsama3)).BeginInit();
            this.SuspendLayout();
            // 
            // lblYemekAdi
            // 
            this.lblYemekAdi.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblYemekAdi.ForeColor = System.Drawing.Color.Maroon;
            this.lblYemekAdi.Location = new System.Drawing.Point(28, 19);
            this.lblYemekAdi.Name = "lblYemekAdi";
            this.lblYemekAdi.Size = new System.Drawing.Size(900, 45);
            this.lblYemekAdi.TabIndex = 0;
            this.lblYemekAdi.Text = "Yemek Adı";
            this.lblYemekAdi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMalzemeler
            // 
            this.lblMalzemeler.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblMalzemeler.ForeColor = System.Drawing.Color.Brown;
            this.lblMalzemeler.Location = new System.Drawing.Point(8, 70);
            this.lblMalzemeler.Name = "lblMalzemeler";
            this.lblMalzemeler.Size = new System.Drawing.Size(900, 30);
            this.lblMalzemeler.TabIndex = 1;
            this.lblMalzemeler.Text = "Malzemeler";
            // 
            // txtMalzemeler
            // 
            this.txtMalzemeler.BackColor = System.Drawing.Color.White;
            this.txtMalzemeler.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMalzemeler.Location = new System.Drawing.Point(8, 103);
            this.txtMalzemeler.Multiline = true;
            this.txtMalzemeler.Name = "txtMalzemeler";
            this.txtMalzemeler.ReadOnly = true;
            this.txtMalzemeler.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMalzemeler.Size = new System.Drawing.Size(254, 87);
            this.txtMalzemeler.TabIndex = 2;
            this.txtMalzemeler.TextChanged += new System.EventHandler(this.txtMalzemeler_TextChanged);
            // 
            // lblHazirlanis
            // 
            this.lblHazirlanis.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHazirlanis.ForeColor = System.Drawing.Color.Brown;
            this.lblHazirlanis.Location = new System.Drawing.Point(30, 289);
            this.lblHazirlanis.Name = "lblHazirlanis";
            this.lblHazirlanis.Size = new System.Drawing.Size(300, 30);
            this.lblHazirlanis.TabIndex = 3;
            this.lblHazirlanis.Text = "Hazırlanışı";
            // 
            // txtHazirlanis
            // 
            this.txtHazirlanis.BackColor = System.Drawing.Color.White;
            this.txtHazirlanis.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtHazirlanis.Location = new System.Drawing.Point(28, 318);
            this.txtHazirlanis.Multiline = true;
            this.txtHazirlanis.Name = "txtHazirlanis";
            this.txtHazirlanis.ReadOnly = true;
            this.txtHazirlanis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtHazirlanis.Size = new System.Drawing.Size(778, 188);
            this.txtHazirlanis.TabIndex = 4;
            // 
            // lblHazirlikSuresi
            // 
            this.lblHazirlikSuresi.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblHazirlikSuresi.ForeColor = System.Drawing.Color.Brown;
            this.lblHazirlikSuresi.Location = new System.Drawing.Point(30, 202);
            this.lblHazirlikSuresi.Name = "lblHazirlikSuresi";
            this.lblHazirlikSuresi.Size = new System.Drawing.Size(200, 35);
            this.lblHazirlikSuresi.TabIndex = 6;
            this.lblHazirlikSuresi.Text = "Hazırlık Süresi";
            this.lblHazirlikSuresi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKisiSayisi
            // 
            this.lblKisiSayisi.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKisiSayisi.ForeColor = System.Drawing.Color.Brown;
            this.lblKisiSayisi.Location = new System.Drawing.Point(364, 202);
            this.lblKisiSayisi.Name = "lblKisiSayisi";
            this.lblKisiSayisi.Size = new System.Drawing.Size(200, 35);
            this.lblKisiSayisi.TabIndex = 7;
            this.lblKisiSayisi.Text = "Kişi Sayısı";
            this.lblKisiSayisi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKalori
            // 
            this.lblKalori.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKalori.ForeColor = System.Drawing.Color.Brown;
            this.lblKalori.Location = new System.Drawing.Point(592, 202);
            this.lblKalori.Name = "lblKalori";
            this.lblKalori.Size = new System.Drawing.Size(200, 35);
            this.lblKalori.TabIndex = 8;
            this.lblKalori.Text = "Kalori";
            this.lblKalori.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picAsama1
            // 
            this.picAsama1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAsama1.Location = new System.Drawing.Point(22, 534);
            this.picAsama1.Name = "picAsama1";
            this.picAsama1.Size = new System.Drawing.Size(265, 129);
            this.picAsama1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAsama1.TabIndex = 10;
            this.picAsama1.TabStop = false;
            // 
            // picAsama2
            // 
            this.picAsama2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAsama2.Location = new System.Drawing.Point(327, 534);
            this.picAsama2.Name = "picAsama2";
            this.picAsama2.Size = new System.Drawing.Size(238, 129);
            this.picAsama2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAsama2.TabIndex = 11;
            this.picAsama2.TabStop = false;
            // 
            // picAsama3
            // 
            this.picAsama3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAsama3.Location = new System.Drawing.Point(608, 534);
            this.picAsama3.Name = "picAsama3";
            this.picAsama3.Size = new System.Drawing.Size(232, 129);
            this.picAsama3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAsama3.TabIndex = 12;
            this.picAsama3.TabStop = false;
            // 
            // txtSure
            // 
            this.txtSure.Location = new System.Drawing.Point(72, 238);
            this.txtSure.Margin = new System.Windows.Forms.Padding(2);
            this.txtSure.Multiline = true;
            this.txtSure.Name = "txtSure";
            this.txtSure.ReadOnly = true;
            this.txtSure.Size = new System.Drawing.Size(160, 26);
            this.txtSure.TabIndex = 14;
            // 
            // txtKisiSayi
            // 
            this.txtKisiSayi.Location = new System.Drawing.Point(384, 242);
            this.txtKisiSayi.Margin = new System.Windows.Forms.Padding(2);
            this.txtKisiSayi.Multiline = true;
            this.txtKisiSayi.Name = "txtKisiSayi";
            this.txtKisiSayi.ReadOnly = true;
            this.txtKisiSayi.Size = new System.Drawing.Size(160, 23);
            this.txtKisiSayi.TabIndex = 15;
            // 
            // txtKalori
            // 
            this.txtKalori.Location = new System.Drawing.Point(634, 238);
            this.txtKalori.Margin = new System.Windows.Forms.Padding(2);
            this.txtKalori.Multiline = true;
            this.txtKalori.Name = "txtKalori";
            this.txtKalori.ReadOnly = true;
            this.txtKalori.Size = new System.Drawing.Size(160, 23);
            this.txtKalori.TabIndex = 16;
            // 
            // btnGeriDönIcon
            // 
            this.btnGeriDönIcon.BackColor = System.Drawing.Color.Maroon;
            this.btnGeriDönIcon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeriDönIcon.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeriDönIcon.ForeColor = System.Drawing.Color.White;
            this.btnGeriDönIcon.IconChar = FontAwesome.Sharp.IconChar.ArrowAltCircleLeft;
            this.btnGeriDönIcon.IconColor = System.Drawing.Color.White;
            this.btnGeriDönIcon.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGeriDönIcon.IconSize = 25;
            this.btnGeriDönIcon.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGeriDönIcon.Location = new System.Drawing.Point(1015, 602);
            this.btnGeriDönIcon.Name = "btnGeriDönIcon";
            this.btnGeriDönIcon.Size = new System.Drawing.Size(115, 61);
            this.btnGeriDönIcon.TabIndex = 17;
            this.btnGeriDönIcon.Text = "Geri Dön";
            this.btnGeriDönIcon.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnGeriDönIcon.UseVisualStyleBackColor = false;
            this.btnGeriDönIcon.Click += new System.EventHandler(this.btnGeriDön);
            // 
            // FrmTarifDetay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(1184, 711);
            this.Controls.Add(this.btnGeriDönIcon);
            this.Controls.Add(this.txtKalori);
            this.Controls.Add(this.txtKisiSayi);
            this.Controls.Add(this.txtSure);
            this.Controls.Add(this.picAsama3);
            this.Controls.Add(this.picAsama2);
            this.Controls.Add(this.picAsama1);
            this.Controls.Add(this.lblKalori);
            this.Controls.Add(this.lblKisiSayisi);
            this.Controls.Add(this.lblHazirlikSuresi);
            this.Controls.Add(this.txtHazirlanis);
            this.Controls.Add(this.lblHazirlanis);
            this.Controls.Add(this.txtMalzemeler);
            this.Controls.Add(this.lblMalzemeler);
            this.Controls.Add(this.lblYemekAdi);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmTarifDetay";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tarif Detayları - Lezzet Dünyası";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmTarifDetay_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picAsama1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAsama2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAsama3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblYemekAdi;
        private System.Windows.Forms.Label lblMalzemeler;
        private System.Windows.Forms.TextBox txtMalzemeler;
        private System.Windows.Forms.Label lblHazirlanis;
        private System.Windows.Forms.TextBox txtHazirlanis;
        private System.Windows.Forms.Label lblHazirlikSuresi;
        private System.Windows.Forms.Label lblKisiSayisi;
        private System.Windows.Forms.Label lblKalori;
        private System.Windows.Forms.PictureBox picAsama1;
        private System.Windows.Forms.PictureBox picAsama2;
        private System.Windows.Forms.PictureBox picAsama3;
        private System.Windows.Forms.TextBox txtSure;
        private System.Windows.Forms.TextBox txtKisiSayi;
        private System.Windows.Forms.TextBox txtKalori;
        private FontAwesome.Sharp.IconButton btnGeriDönIcon;
    }
}