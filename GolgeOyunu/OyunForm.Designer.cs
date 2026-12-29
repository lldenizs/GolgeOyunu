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
            this.tmrHareket = new System.Windows.Forms.Timer(this.components);
            this.tmrSure = new System.Windows.Forms.Timer(this.components);
            this.btnDurdur = new System.Windows.Forms.Button();
            this.lblDuraklatildi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picOyuncu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAltin)).BeginInit();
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
            // OyunForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(640, 480);
            this.Controls.Add(this.lblDuraklatildi);
            this.Controls.Add(this.btnDurdur);
            this.Controls.Add(this.lblPuan);
            this.Controls.Add(this.lblSeviye);
            this.Controls.Add(this.lblSure);
            this.Controls.Add(this.lblUstBar);
            this.Controls.Add(this.picOyuncu);
            this.Controls.Add(this.picAltin);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "OyunForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gölge - Oyun";
            this.Deactivate += new System.EventHandler(this.OyunForm_Deactivate);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OyunForm_FormClosing);
            this.Load += new System.EventHandler(this.OyunForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OyunForm_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.OyunForm_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.picOyuncu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAltin)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblPuan;
        private System.Windows.Forms.Label lblSeviye;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.Label lblUstBar;
        private System.Windows.Forms.PictureBox picOyuncu;
        private System.Windows.Forms.PictureBox picAltin;
        private System.Windows.Forms.Timer tmrHareket;
        private System.Windows.Forms.Timer tmrSure;
        private System.Windows.Forms.Button btnDurdur;
        private System.Windows.Forms.Label lblDuraklatildi;
    }
}
