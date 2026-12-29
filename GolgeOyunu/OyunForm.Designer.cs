namespace GolgeOyunu
{
    partial class OyunForm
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
            this.components = new System.ComponentModel.Container();
            this.lblPuan = new System.Windows.Forms.Label();
            this.lblSeviye = new System.Windows.Forms.Label();
            this.lblSure = new System.Windows.Forms.Label();
            this.lblUstBar = new System.Windows.Forms.Label();
            this.picOyuncu = new System.Windows.Forms.PictureBox();
            this.picAltin = new System.Windows.Forms.PictureBox();
            this.picDuvarSol = new System.Windows.Forms.PictureBox();
            this.picDuvarSag = new System.Windows.Forms.PictureBox();
            this.picDuvarUst = new System.Windows.Forms.PictureBox();
            this.picDuvarAlt = new System.Windows.Forms.PictureBox();
            this.tmrHareket = new System.Windows.Forms.Timer(this.components);
            this.tmrSure = new System.Windows.Forms.Timer(this.components);
            this.btnDurdur = new System.Windows.Forms.Button();
            this.lblDuraklatildi = new System.Windows.Forms.Label();
            this.pbSure = new System.Windows.Forms.ProgressBar();
            this.pnlAlan = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.picOyuncu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAltin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDuvarSol)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDuvarSag)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDuvarUst)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDuvarAlt)).BeginInit();
            this.pnlAlan.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblPuan
            // 
            this.lblPuan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.lblPuan.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPuan.ForeColor = System.Drawing.Color.White;
            this.lblPuan.Location = new System.Drawing.Point(14, 8);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(140, 26);
            this.lblPuan.TabIndex = 1;
            this.lblPuan.Text = "Puan: 0";
            this.lblPuan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSeviye
            // 
            this.lblSeviye.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.lblSeviye.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSeviye.ForeColor = System.Drawing.Color.White;
            this.lblSeviye.Location = new System.Drawing.Point(170, 8);
            this.lblSeviye.Name = "lblSeviye";
            this.lblSeviye.Size = new System.Drawing.Size(120, 26);
            this.lblSeviye.TabIndex = 2;
            this.lblSeviye.Text = "Seviye: 1";
            this.lblSeviye.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSure
            // 
            this.lblSure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.lblSure.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSure.ForeColor = System.Drawing.Color.White;
            this.lblSure.Location = new System.Drawing.Point(310, 8);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(170, 26);
            this.lblSure.TabIndex = 3;
            this.lblSure.Text = "Süre: 0 / 30";
            this.lblSure.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblUstBar
            // 
            this.lblUstBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.lblUstBar.Location = new System.Drawing.Point(0, 0);
            this.lblUstBar.Name = "lblUstBar";
            this.lblUstBar.Size = new System.Drawing.Size(640, 42);
            this.lblUstBar.TabIndex = 4;
            // 
            // picOyuncu
            // 
            this.picOyuncu.BackColor = System.Drawing.Color.Transparent;
            this.picOyuncu.Location = new System.Drawing.Point(302, 240);
            this.picOyuncu.Name = "picOyuncu";
            this.picOyuncu.Size = new System.Drawing.Size(36, 36);
            this.picOyuncu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOyuncu.TabIndex = 5;
            this.picOyuncu.TabStop = false;
            this.picOyuncu.Paint += new System.Windows.Forms.PaintEventHandler(this.Karakter_Paint);
            // 
            // picAltin
            // 
            this.picAltin.BackColor = System.Drawing.Color.Transparent;
            this.picAltin.Location = new System.Drawing.Point(100, 120);
            this.picAltin.Name = "picAltin";
            this.picAltin.Size = new System.Drawing.Size(26, 26);
            this.picAltin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAltin.TabIndex = 6;
            this.picAltin.TabStop = false;
            // 
            // picDuvarSol
            // 
            this.picDuvarSol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(108)))), ((int)(((byte)(160)))));
            this.picDuvarSol.Location = new System.Drawing.Point(130, 170);
            this.picDuvarSol.Name = "picDuvarSol";
            this.picDuvarSol.Size = new System.Drawing.Size(24, 180);
            this.picDuvarSol.TabIndex = 10;
            this.picDuvarSol.TabStop = false;
            // 
            // picDuvarSag
            // 
            this.picDuvarSag.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(108)))), ((int)(((byte)(160)))));
            this.picDuvarSag.Location = new System.Drawing.Point(486, 170);
            this.picDuvarSag.Name = "picDuvarSag";
            this.picDuvarSag.Size = new System.Drawing.Size(24, 180);
            this.picDuvarSag.TabIndex = 11;
            this.picDuvarSag.TabStop = false;
            // 
            // picDuvarUst
            // 
            this.picDuvarUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(108)))), ((int)(((byte)(160)))));
            this.picDuvarUst.Location = new System.Drawing.Point(250, 120);
            this.picDuvarUst.Name = "picDuvarUst";
            this.picDuvarUst.Size = new System.Drawing.Size(140, 24);
            this.picDuvarUst.TabIndex = 12;
            this.picDuvarUst.TabStop = false;
            // 
            // picDuvarAlt
            // 
            this.picDuvarAlt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(108)))), ((int)(((byte)(160)))));
            this.picDuvarAlt.Location = new System.Drawing.Point(250, 380);
            this.picDuvarAlt.Name = "picDuvarAlt";
            this.picDuvarAlt.Size = new System.Drawing.Size(140, 24);
            this.picDuvarAlt.TabIndex = 13;
            this.picDuvarAlt.TabStop = false;
            // 
            // tmrHareket
            // 
            this.tmrHareket.Interval = 50;
            this.tmrHareket.Tick += new System.EventHandler(this.tmrHareket_Tick);
            // 
            // tmrSure
            // 
            this.tmrSure.Interval = 1000;
            this.tmrSure.Tick += new System.EventHandler(this.tmrSure_Tick);
            // 
            // btnDurdur
            // 
            this.btnDurdur.BackColor = System.Drawing.Color.White;
            this.btnDurdur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDurdur.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDurdur.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.btnDurdur.Location = new System.Drawing.Point(516, 5);
            this.btnDurdur.Name = "btnDurdur";
            this.btnDurdur.Size = new System.Drawing.Size(110, 32);
            this.btnDurdur.TabIndex = 7;
            this.btnDurdur.Text = "Durdur";
            this.btnDurdur.UseVisualStyleBackColor = false;
            this.btnDurdur.Click += new System.EventHandler(this.btnDurdur_Click);
            this.btnDurdur.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.btnDurdur_PreviewKeyDown);
            // 
            // lblDuraklatildi
            // 
            this.lblDuraklatildi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.lblDuraklatildi.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblDuraklatildi.ForeColor = System.Drawing.Color.White;
            this.lblDuraklatildi.Location = new System.Drawing.Point(170, 150);
            this.lblDuraklatildi.Name = "lblDuraklatildi";
            this.lblDuraklatildi.Size = new System.Drawing.Size(300, 60);
            this.lblDuraklatildi.TabIndex = 8;
            this.lblDuraklatildi.Text = "DURAKLATILDI";
            this.lblDuraklatildi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDuraklatildi.Visible = false;
            // 
            // pbSure
            // 
            this.pbSure.Location = new System.Drawing.Point(0, 42);
            this.pbSure.Name = "pbSure";
            this.pbSure.Size = new System.Drawing.Size(640, 8);
            this.pbSure.TabIndex = 9;
            // 
            // pnlAlan
            // 
            this.pnlAlan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.pnlAlan.Controls.Add(this.lblDuraklatildi);
            this.pnlAlan.Controls.Add(this.btnDurdur);
            this.pnlAlan.Controls.Add(this.lblPuan);
            this.pnlAlan.Controls.Add(this.lblSeviye);
            this.pnlAlan.Controls.Add(this.lblSure);
            this.pnlAlan.Controls.Add(this.lblUstBar);
            this.pnlAlan.Controls.Add(this.pbSure);
            this.pnlAlan.Controls.Add(this.picOyuncu);
            this.pnlAlan.Controls.Add(this.picAltin);
            this.pnlAlan.Controls.Add(this.picDuvarSol);
            this.pnlAlan.Controls.Add(this.picDuvarSag);
            this.pnlAlan.Controls.Add(this.picDuvarUst);
            this.pnlAlan.Controls.Add(this.picDuvarAlt);
            this.pnlAlan.Location = new System.Drawing.Point(0, 0);
            this.pnlAlan.Name = "pnlAlan";
            this.pnlAlan.Size = new System.Drawing.Size(640, 480);
            this.pnlAlan.TabIndex = 0;
            // 
            // OyunForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(26)))), ((int)(((byte)(54)))));
            this.ClientSize = new System.Drawing.Size(640, 480);
            this.Controls.Add(this.pnlAlan);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Name = "OyunForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gölge - Oyun";
            this.Deactivate += new System.EventHandler(this.OyunForm_Deactivate);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OyunForm_FormClosing);
            this.Load += new System.EventHandler(this.OyunForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OyunForm_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.OyunForm_KeyUp);
            this.Resize += new System.EventHandler(this.OyunForm_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.picOyuncu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAltin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDuvarSol)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDuvarSag)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDuvarUst)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picDuvarAlt)).EndInit();
            this.pnlAlan.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblPuan;
        private System.Windows.Forms.Label lblSeviye;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.Label lblUstBar;
        private System.Windows.Forms.PictureBox picOyuncu;
        private System.Windows.Forms.PictureBox picAltin;
        private System.Windows.Forms.PictureBox picDuvarSol;
        private System.Windows.Forms.PictureBox picDuvarSag;
        private System.Windows.Forms.PictureBox picDuvarUst;
        private System.Windows.Forms.PictureBox picDuvarAlt;
        private System.Windows.Forms.Timer tmrHareket;
        private System.Windows.Forms.Timer tmrSure;
        private System.Windows.Forms.Button btnDurdur;
        private System.Windows.Forms.Label lblDuraklatildi;
        private System.Windows.Forms.ProgressBar pbSure;
        private System.Windows.Forms.Panel pnlAlan;
    }
}
