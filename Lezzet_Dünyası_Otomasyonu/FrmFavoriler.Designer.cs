namespace Lezzet_dünyasi_otomasyonu
{
    partial class FrmFavoriler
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
            this.lstFavoriler = new System.Windows.Forms.ListBox();
            this.lblFavoriSayi = new System.Windows.Forms.Label();
            this.lblFavorilerBaslik = new System.Windows.Forms.Label();
            this.btnKaldir = new FontAwesome.Sharp.IconButton();
            this.btnAnaSayfa = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // lstFavoriler
            // 
            this.lstFavoriler.FormattingEnabled = true;
            this.lstFavoriler.Location = new System.Drawing.Point(16, 101);
            this.lstFavoriler.Name = "lstFavoriler";
            this.lstFavoriler.Size = new System.Drawing.Size(731, 277);
            this.lstFavoriler.TabIndex = 0;
            this.lstFavoriler.DoubleClick += new System.EventHandler(this.lstFavoriler_DoubleClick);
            // 
            // lblFavoriSayi
            // 
            this.lblFavoriSayi.AutoSize = true;
            this.lblFavoriSayi.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFavoriSayi.ForeColor = System.Drawing.Color.Maroon;
            this.lblFavoriSayi.Location = new System.Drawing.Point(12, 78);
            this.lblFavoriSayi.Name = "lblFavoriSayi";
            this.lblFavoriSayi.Size = new System.Drawing.Size(145, 20);
            this.lblFavoriSayi.TabIndex = 2;
            this.lblFavoriSayi.Text = "Favori Tarif Sayınız: 0";
            // 
            // lblFavorilerBaslik
            // 
            this.lblFavorilerBaslik.AutoSize = true;
            this.lblFavorilerBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblFavorilerBaslik.ForeColor = System.Drawing.Color.Maroon;
            this.lblFavorilerBaslik.Location = new System.Drawing.Point(12, 20);
            this.lblFavorilerBaslik.Name = "lblFavorilerBaslik";
            this.lblFavorilerBaslik.Size = new System.Drawing.Size(171, 21);
            this.lblFavorilerBaslik.TabIndex = 3;
            this.lblFavorilerBaslik.Text = "♥ FAVORİ TARİFLERİM";
            // 
            // btnKaldir
            // 
            this.btnKaldir.BackColor = System.Drawing.Color.Maroon;
            this.btnKaldir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaldir.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaldir.ForeColor = System.Drawing.Color.White;
            this.btnKaldir.IconChar = FontAwesome.Sharp.IconChar.Trash;
            this.btnKaldir.IconColor = System.Drawing.Color.White;
            this.btnKaldir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnKaldir.IconSize = 25;
            this.btnKaldir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKaldir.Location = new System.Drawing.Point(219, 384);
            this.btnKaldir.Name = "btnKaldir";
            this.btnKaldir.Size = new System.Drawing.Size(345, 41);
            this.btnKaldir.TabIndex = 4;
            this.btnKaldir.Text = "Favorilerimden Kaldır";
            this.btnKaldir.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKaldir.UseVisualStyleBackColor = false;
            this.btnKaldir.Click += new System.EventHandler(this.btnKaldir_Click_1);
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
            this.btnAnaSayfa.Location = new System.Drawing.Point(1003, 617);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Size = new System.Drawing.Size(140, 52);
            this.btnAnaSayfa.TabIndex = 5;
            this.btnAnaSayfa.Text = "Ana Sayfa";
            this.btnAnaSayfa.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAnaSayfa.UseVisualStyleBackColor = false;
            this.btnAnaSayfa.Click += new System.EventHandler(this.btnAnaSayfaIcon_Click);
            // 
            // FrmFavoriler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(1184, 711);
            this.Controls.Add(this.btnAnaSayfa);
            this.Controls.Add(this.btnKaldir);
            this.Controls.Add(this.lblFavorilerBaslik);
            this.Controls.Add(this.lblFavoriSayi);
            this.Controls.Add(this.lstFavoriler);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmFavoriler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Favoriler - Lezzet Dünyası";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmFavoriler_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstFavoriler;
        private System.Windows.Forms.Label lblFavoriSayi;
        private System.Windows.Forms.Label lblFavorilerBaslik;
        private FontAwesome.Sharp.IconButton btnKaldir;
        private FontAwesome.Sharp.IconButton btnAnaSayfa;
    }
}