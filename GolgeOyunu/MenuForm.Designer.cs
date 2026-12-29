namespace GolgeOyunu
{
    partial class MenuForm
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuOyun = new System.Windows.Forms.ToolStripMenuItem();
            this.menuYeniOyun = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSonOyunuIzle = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSkorlar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCikis = new System.Windows.Forms.ToolStripMenuItem();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.picOyuncu = new System.Windows.Forms.PictureBox();
            this.lblOyuncuKural = new System.Windows.Forms.Label();
            this.picGolge = new System.Windows.Forms.PictureBox();
            this.lblGolgeKural = new System.Windows.Forms.Label();
            this.picAltin = new System.Windows.Forms.PictureBox();
            this.lblAltinKural = new System.Windows.Forms.Label();
            this.lblIpucu = new System.Windows.Forms.Label();
            this.grpAyarlar = new System.Windows.Forms.GroupBox();
            this.lblHiz = new System.Windows.Forms.Label();
            this.cmbHiz = new System.Windows.Forms.ComboBox();
            this.chkAlanlar = new System.Windows.Forms.CheckBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOyuncu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGolge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAltin)).BeginInit();
            this.grpAyarlar.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuOyun,
            this.menuSkorlar,
            this.menuCikis});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(520, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuOyun
            // 
            this.menuOyun.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuYeniOyun,
            this.menuSonOyunuIzle});
            this.menuOyun.Name = "menuOyun";
            this.menuOyun.Size = new System.Drawing.Size(48, 20);
            this.menuOyun.Text = "Oyun";
            // 
            // menuYeniOyun
            // 
            this.menuYeniOyun.Name = "menuYeniOyun";
            this.menuYeniOyun.Size = new System.Drawing.Size(180, 22);
            this.menuYeniOyun.Text = "Yeni Oyun";
            this.menuYeniOyun.Click += new System.EventHandler(this.menuYeniOyun_Click);
            // 
            // menuSonOyunuIzle
            // 
            this.menuSonOyunuIzle.Name = "menuSonOyunuIzle";
            this.menuSonOyunuIzle.Size = new System.Drawing.Size(180, 22);
            this.menuSonOyunuIzle.Text = "Son Oyunu İzle";
            this.menuSonOyunuIzle.Click += new System.EventHandler(this.menuSonOyunuIzle_Click);
            // 
            // menuSkorlar
            // 
            this.menuSkorlar.Name = "menuSkorlar";
            this.menuSkorlar.Size = new System.Drawing.Size(55, 20);
            this.menuSkorlar.Text = "Skorlar";
            this.menuSkorlar.Click += new System.EventHandler(this.menuSkorlar_Click);
            // 
            // menuCikis
            // 
            this.menuCikis.Name = "menuCikis";
            this.menuCikis.Size = new System.Drawing.Size(44, 20);
            this.menuCikis.Text = "Çıkış";
            this.menuCikis.Click += new System.EventHandler(this.menuCikis_Click);
            // 
            // lblHosgeldin
            // 
            this.lblHosgeldin.AutoSize = true;
            this.lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.lblHosgeldin.Location = new System.Drawing.Point(180, 48);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(137, 32);
            this.lblHosgeldin.TabIndex = 1;
            this.lblHosgeldin.Text = "Hoş geldin";
            // 
            // picOyuncu
            // 
            this.picOyuncu.BackColor = System.Drawing.Color.Transparent;
            this.picOyuncu.Location = new System.Drawing.Point(50, 110);
            this.picOyuncu.Name = "picOyuncu";
            this.picOyuncu.Size = new System.Drawing.Size(48, 48);
            this.picOyuncu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOyuncu.TabIndex = 2;
            this.picOyuncu.TabStop = false;
            // 
            // lblOyuncuKural
            // 
            this.lblOyuncuKural.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblOyuncuKural.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.lblOyuncuKural.Location = new System.Drawing.Point(115, 110);
            this.lblOyuncuKural.Name = "lblOyuncuKural";
            this.lblOyuncuKural.Size = new System.Drawing.Size(370, 48);
            this.lblOyuncuKural.TabIndex = 3;
            this.lblOyuncuKural.Text = "Bu sensin. Ok tuşlarıyla kaç ve altınları topla.\nDuvarların içinden geçemezsin.";
            this.lblOyuncuKural.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picGolge
            // 
            this.picGolge.BackColor = System.Drawing.Color.Transparent;
            this.picGolge.Location = new System.Drawing.Point(50, 170);
            this.picGolge.Name = "picGolge";
            this.picGolge.Size = new System.Drawing.Size(48, 48);
            this.picGolge.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picGolge.TabIndex = 4;
            this.picGolge.TabStop = false;
            // 
            // lblGolgeKural
            // 
            this.lblGolgeKural.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGolgeKural.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.lblGolgeKural.Location = new System.Drawing.Point(115, 170);
            this.lblGolgeKural.Name = "lblGolgeKural";
            this.lblGolgeKural.Size = new System.Drawing.Size(370, 48);
            this.lblGolgeKural.TabIndex = 5;
            this.lblGolgeKural.Text = "Bu gölgen. 10 saniye önceki hareketlerini tekrar eder.\nDeğersen oyun biter. Soluk" +
    " görünürken zararsızdır.";
            this.lblGolgeKural.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picAltin
            // 
            this.picAltin.BackColor = System.Drawing.Color.Transparent;
            this.picAltin.Location = new System.Drawing.Point(56, 236);
            this.picAltin.Name = "picAltin";
            this.picAltin.Size = new System.Drawing.Size(36, 36);
            this.picAltin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAltin.TabIndex = 6;
            this.picAltin.TabStop = false;
            // 
            // lblAltinKural
            // 
            this.lblAltinKural.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAltinKural.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.lblAltinKural.Location = new System.Drawing.Point(115, 230);
            this.lblAltinKural.Name = "lblAltinKural";
            this.lblAltinKural.Size = new System.Drawing.Size(370, 48);
            this.lblAltinKural.TabIndex = 7;
            this.lblAltinKural.Text = "Her altın +10 puan, hayatta kaldığın her saniye +1 puan.";
            this.lblAltinKural.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblIpucu
            // 
            this.lblIpucu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblIpucu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(84)))), ((int)(((byte)(204)))));
            this.lblIpucu.Location = new System.Drawing.Point(0, 372);
            this.lblIpucu.Name = "lblIpucu";
            this.lblIpucu.Size = new System.Drawing.Size(520, 28);
            this.lblIpucu.TabIndex = 8;
            this.lblIpucu.Text = "Başlamak için Oyun > Yeni Oyun   (Boşluk: durdur / devam)";
            this.lblIpucu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpAyarlar
            // 
            this.grpAyarlar.Controls.Add(this.lblHiz);
            this.grpAyarlar.Controls.Add(this.cmbHiz);
            this.grpAyarlar.Controls.Add(this.chkAlanlar);
            this.grpAyarlar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpAyarlar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.grpAyarlar.Location = new System.Drawing.Point(40, 290);
            this.grpAyarlar.Name = "grpAyarlar";
            this.grpAyarlar.Size = new System.Drawing.Size(440, 70);
            this.grpAyarlar.TabIndex = 9;
            this.grpAyarlar.TabStop = false;
            this.grpAyarlar.Text = "Oyun ayarları";
            // 
            // lblHiz
            // 
            this.lblHiz.AutoSize = true;
            this.lblHiz.Location = new System.Drawing.Point(14, 32);
            this.lblHiz.Name = "lblHiz";
            this.lblHiz.Size = new System.Drawing.Size(30, 19);
            this.lblHiz.TabIndex = 0;
            this.lblHiz.Text = "Hız:";
            // 
            // cmbHiz
            // 
            this.cmbHiz.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHiz.FormattingEnabled = true;
            this.cmbHiz.Items.AddRange(new object[] {
            "Yavaş",
            "Normal",
            "Hızlı"});
            this.cmbHiz.Location = new System.Drawing.Point(54, 28);
            this.cmbHiz.Name = "cmbHiz";
            this.cmbHiz.Size = new System.Drawing.Size(110, 25);
            this.cmbHiz.TabIndex = 1;
            // 
            // chkAlanlar
            // 
            this.chkAlanlar.AutoSize = true;
            this.chkAlanlar.Location = new System.Drawing.Point(190, 30);
            this.chkAlanlar.Name = "chkAlanlar";
            this.chkAlanlar.Size = new System.Drawing.Size(205, 23);
            this.chkAlanlar.TabIndex = 2;
            this.chkAlanlar.Text = "Çarpışma alanlarını göster";
            this.chkAlanlar.UseVisualStyleBackColor = true;
            // 
            // MenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(520, 414);
            this.Controls.Add(this.lblHosgeldin);
            this.Controls.Add(this.picOyuncu);
            this.Controls.Add(this.lblOyuncuKural);
            this.Controls.Add(this.picGolge);
            this.Controls.Add(this.lblGolgeKural);
            this.Controls.Add(this.picAltin);
            this.Controls.Add(this.lblAltinKural);
            this.Controls.Add(this.lblIpucu);
            this.Controls.Add(this.grpAyarlar);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "MenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gölge - Menü";
            this.Load += new System.EventHandler(this.MenuForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picOyuncu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picGolge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAltin)).EndInit();
            this.grpAyarlar.ResumeLayout(false);
            this.grpAyarlar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuOyun;
        private System.Windows.Forms.ToolStripMenuItem menuYeniOyun;
        private System.Windows.Forms.ToolStripMenuItem menuSonOyunuIzle;
        private System.Windows.Forms.ToolStripMenuItem menuSkorlar;
        private System.Windows.Forms.ToolStripMenuItem menuCikis;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.PictureBox picOyuncu;
        private System.Windows.Forms.Label lblOyuncuKural;
        private System.Windows.Forms.PictureBox picGolge;
        private System.Windows.Forms.Label lblGolgeKural;
        private System.Windows.Forms.PictureBox picAltin;
        private System.Windows.Forms.Label lblAltinKural;
        private System.Windows.Forms.Label lblIpucu;
        private System.Windows.Forms.GroupBox grpAyarlar;
        private System.Windows.Forms.Label lblHiz;
        private System.Windows.Forms.ComboBox cmbHiz;
        private System.Windows.Forms.CheckBox chkAlanlar;
    }
}
