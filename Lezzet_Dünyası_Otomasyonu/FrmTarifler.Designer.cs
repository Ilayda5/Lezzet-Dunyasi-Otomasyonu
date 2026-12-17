namespace Lezzet_dünyasi_otomasyonu
{
    partial class FrmTarifler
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.lstTarifler = new System.Windows.Forms.ListBox();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblKategori = new System.Windows.Forms.Label();
            this.lblYemekTarifleri = new System.Windows.Forms.Label();
            this.btnYeniTarif = new FontAwesome.Sharp.IconButton();
            this.btnDetaylarıGör = new FontAwesome.Sharp.IconButton();
            this.btnFavorile = new FontAwesome.Sharp.IconButton();
            this.btnSil = new FontAwesome.Sharp.IconButton();
            this.btnAnaSayfa = new FontAwesome.Sharp.IconButton();
            this.btnAra = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblBaslik.ForeColor = System.Drawing.Color.DarkRed;
            this.lblBaslik.Location = new System.Drawing.Point(30, 25);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(137, 37);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "TARİFLER";
            // 
            // txtArama
            // 
            this.txtArama.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtArama.Location = new System.Drawing.Point(30, 95);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(300, 27);
            this.txtArama.TabIndex = 1;
            // 
            // lstTarifler
            // 
            this.lstTarifler.BackColor = System.Drawing.Color.White;
            this.lstTarifler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstTarifler.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lstTarifler.FormattingEnabled = true;
            this.lstTarifler.IntegralHeight = false;
            this.lstTarifler.ItemHeight = 21;
            this.lstTarifler.Location = new System.Drawing.Point(30, 223);
            this.lstTarifler.Name = "lstTarifler";
            this.lstTarifler.Size = new System.Drawing.Size(850, 278);
            this.lstTarifler.TabIndex = 6;
            this.lstTarifler.DoubleClick += new System.EventHandler(this.lstTarifler_DoubleClick);
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(30, 155);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(300, 28);
            this.cmbKategori.TabIndex = 7;
            this.cmbKategori.SelectedIndexChanged += new System.EventHandler(this.cmbKategori_SelectedIndexChanged);
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblKategori.ForeColor = System.Drawing.Color.Maroon;
            this.lblKategori.Location = new System.Drawing.Point(27, 135);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(106, 17);
            this.lblKategori.TabIndex = 9;
            this.lblKategori.Text = "Kategori Seçiniz";
            // 
            // lblYemekTarifleri
            // 
            this.lblYemekTarifleri.AutoSize = true;
            this.lblYemekTarifleri.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblYemekTarifleri.ForeColor = System.Drawing.Color.Maroon;
            this.lblYemekTarifleri.Location = new System.Drawing.Point(25, 195);
            this.lblYemekTarifleri.Name = "lblYemekTarifleri";
            this.lblYemekTarifleri.Size = new System.Drawing.Size(142, 25);
            this.lblYemekTarifleri.TabIndex = 10;
            this.lblYemekTarifleri.Text = "Yemek Tarifleri";
            // 
            // btnYeniTarif
            // 
            this.btnYeniTarif.BackColor = System.Drawing.Color.Maroon;
            this.btnYeniTarif.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeniTarif.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYeniTarif.ForeColor = System.Drawing.Color.White;
            this.btnYeniTarif.IconChar = FontAwesome.Sharp.IconChar.PlusCircle;
            this.btnYeniTarif.IconColor = System.Drawing.Color.White;
            this.btnYeniTarif.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnYeniTarif.IconSize = 25;
            this.btnYeniTarif.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnYeniTarif.Location = new System.Drawing.Point(142, 536);
            this.btnYeniTarif.Name = "btnYeniTarif";
            this.btnYeniTarif.Size = new System.Drawing.Size(220, 50);
            this.btnYeniTarif.TabIndex = 12;
            this.btnYeniTarif.Text = "Yeni Tarif Ekle";
            this.btnYeniTarif.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnYeniTarif.UseVisualStyleBackColor = false;
            this.btnYeniTarif.Click += new System.EventHandler(this.btnYeniTarifIcon_Click);
            // 
            // btnDetaylarıGör
            // 
            this.btnDetaylarıGör.BackColor = System.Drawing.Color.Maroon;
            this.btnDetaylarıGör.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetaylarıGör.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnDetaylarıGör.ForeColor = System.Drawing.Color.White;
            this.btnDetaylarıGör.IconChar = FontAwesome.Sharp.IconChar.Eye;
            this.btnDetaylarıGör.IconColor = System.Drawing.Color.White;
            this.btnDetaylarıGör.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnDetaylarıGör.IconSize = 25;
            this.btnDetaylarıGör.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDetaylarıGör.Location = new System.Drawing.Point(498, 536);
            this.btnDetaylarıGör.Name = "btnDetaylarıGör";
            this.btnDetaylarıGör.Size = new System.Drawing.Size(220, 50);
            this.btnDetaylarıGör.TabIndex = 13;
            this.btnDetaylarıGör.Text = "Detayları Gör";
            this.btnDetaylarıGör.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDetaylarıGör.UseVisualStyleBackColor = false;
            this.btnDetaylarıGör.Click += new System.EventHandler(this.btnDetaylarıGörIcon_Click);
            // 
            // btnFavorile
            // 
            this.btnFavorile.BackColor = System.Drawing.Color.Maroon;
            this.btnFavorile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorile.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnFavorile.ForeColor = System.Drawing.Color.White;
            this.btnFavorile.IconChar = FontAwesome.Sharp.IconChar.Heart;
            this.btnFavorile.IconColor = System.Drawing.Color.White;
            this.btnFavorile.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnFavorile.IconSize = 25;
            this.btnFavorile.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFavorile.Location = new System.Drawing.Point(142, 625);
            this.btnFavorile.Name = "btnFavorile";
            this.btnFavorile.Size = new System.Drawing.Size(220, 50);
            this.btnFavorile.TabIndex = 14;
            this.btnFavorile.Text = "Favorile";
            this.btnFavorile.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnFavorile.UseVisualStyleBackColor = false;
            this.btnFavorile.Click += new System.EventHandler(this.btnFavorileIcon_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.Maroon;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.IconChar = FontAwesome.Sharp.IconChar.Trash;
            this.btnSil.IconColor = System.Drawing.Color.White;
            this.btnSil.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSil.IconSize = 25;
            this.btnSil.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSil.Location = new System.Drawing.Point(498, 625);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(220, 50);
            this.btnSil.TabIndex = 15;
            this.btnSil.Text = "Sil";
            this.btnSil.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSilIcon_Click);
            // 
            // btnAnaSayfa
            // 
            this.btnAnaSayfa.BackColor = System.Drawing.Color.Maroon;
            this.btnAnaSayfa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnaSayfa.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnAnaSayfa.ForeColor = System.Drawing.Color.White;
            this.btnAnaSayfa.IconChar = FontAwesome.Sharp.IconChar.House;
            this.btnAnaSayfa.IconColor = System.Drawing.Color.White;
            this.btnAnaSayfa.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAnaSayfa.IconSize = 25;
            this.btnAnaSayfa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAnaSayfa.Location = new System.Drawing.Point(1002, 633);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Size = new System.Drawing.Size(134, 42);
            this.btnAnaSayfa.TabIndex = 16;
            this.btnAnaSayfa.Text = "Ana Sayfa";
            this.btnAnaSayfa.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAnaSayfa.UseVisualStyleBackColor = false;
            this.btnAnaSayfa.Click += new System.EventHandler(this.btnAnaSayfaIcon_Click);
            // 
            // btnAra
            // 
            this.btnAra.BackColor = System.Drawing.Color.Maroon;
            this.btnAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAra.ForeColor = System.Drawing.Color.White;
            this.btnAra.IconChar = FontAwesome.Sharp.IconChar.SearchMinus;
            this.btnAra.IconColor = System.Drawing.Color.White;
            this.btnAra.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAra.IconSize = 22;
            this.btnAra.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAra.Location = new System.Drawing.Point(351, 94);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(77, 28);
            this.btnAra.TabIndex = 17;
            this.btnAra.Text = "Ara";
            this.btnAra.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.btnAraIcon_Click);
            // 
            // FrmTarifler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(1184, 711);
            this.Controls.Add(this.btnAra);
            this.Controls.Add(this.btnAnaSayfa);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnFavorile);
            this.Controls.Add(this.btnDetaylarıGör);
            this.Controls.Add(this.btnYeniTarif);
            this.Controls.Add(this.lblYemekTarifleri);
            this.Controls.Add(this.lblKategori);
            this.Controls.Add(this.cmbKategori);
            this.Controls.Add(this.lstTarifler);
            this.Controls.Add(this.txtArama);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmTarifler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tarifler";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmTarifler_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.ListBox lstTarifler;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.Label lblYemekTarifleri;
        private FontAwesome.Sharp.IconButton btnYeniTarif;
        private FontAwesome.Sharp.IconButton btnDetaylarıGör;
        private FontAwesome.Sharp.IconButton btnFavorile;
        private FontAwesome.Sharp.IconButton btnSil;
        private FontAwesome.Sharp.IconButton btnAnaSayfa;
        private FontAwesome.Sharp.IconButton btnAra;
    }
}