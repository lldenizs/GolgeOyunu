namespace GolgeOyunu
{
    partial class TekrarForm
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
            this.lblDurum = new System.Windows.Forms.Label();
            this.btnBastan = new System.Windows.Forms.Button();
            this.btnHiz = new System.Windows.Forms.Button();
            this.lblUstBar = new System.Windows.Forms.Label();
            this.picOyuncu = new System.Windows.Forms.PictureBox();
            this.picAltin = new System.Windows.Forms.PictureBox();
            this.tmrTekrar = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picOyuncu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAltin)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDurum
            // 
            this.lblDurum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.White;
            this.lblDurum.Location = new System.Drawing.Point(14, 8);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(360, 26);
            this.lblDurum.TabIndex = 0;
            this.lblDurum.Text = "Tekrar";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnBastan
            // 
            this.btnBastan.BackColor = System.Drawing.Color.White;
            this.btnBastan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBastan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBastan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.btnBastan.Location = new System.Drawing.Point(396, 5);
            this.btnBastan.Name = "btnBastan";
            this.btnBastan.Size = new System.Drawing.Size(120, 32);
            this.btnBastan.TabIndex = 1;
            this.btnBastan.Text = "Baştan İzle";
            this.btnBastan.UseVisualStyleBackColor = false;
            this.btnBastan.Click += new System.EventHandler(this.btnBastan_Click);
            // 
            // btnHiz
            // 
            this.btnHiz.BackColor = System.Drawing.Color.White;
            this.btnHiz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHiz.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnHiz.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.btnHiz.Location = new System.Drawing.Point(526, 5);
            this.btnHiz.Name = "btnHiz";
            this.btnHiz.Size = new System.Drawing.Size(100, 32);
            this.btnHiz.TabIndex = 2;
            this.btnHiz.Text = "Hız: 1x";
            this.btnHiz.UseVisualStyleBackColor = false;
            this.btnHiz.Click += new System.EventHandler(this.btnHiz_Click);
            // 
            // lblUstBar
            // 
            this.lblUstBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.lblUstBar.Location = new System.Drawing.Point(0, 0);
            this.lblUstBar.Name = "lblUstBar";
            this.lblUstBar.Size = new System.Drawing.Size(640, 42);
            this.lblUstBar.TabIndex = 3;
            // 
            // picOyuncu
            // 
            this.picOyuncu.BackColor = System.Drawing.Color.Transparent;
            this.picOyuncu.Location = new System.Drawing.Point(302, 240);
            this.picOyuncu.Name = "picOyuncu";
            this.picOyuncu.Size = new System.Drawing.Size(36, 36);
            this.picOyuncu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOyuncu.TabIndex = 4;
            this.picOyuncu.TabStop = false;
            // 
            // picAltin
            // 
            this.picAltin.BackColor = System.Drawing.Color.Transparent;
            this.picAltin.Location = new System.Drawing.Point(100, 120);
            this.picAltin.Name = "picAltin";
            this.picAltin.Size = new System.Drawing.Size(26, 26);
            this.picAltin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAltin.TabIndex = 5;
            this.picAltin.TabStop = false;
            // 
            // tmrTekrar
            // 
            this.tmrTekrar.Interval = 50;
            this.tmrTekrar.Tick += new System.EventHandler(this.tmrTekrar_Tick);
            // 
            // TekrarForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(640, 480);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.btnBastan);
            this.Controls.Add(this.btnHiz);
            this.Controls.Add(this.lblUstBar);
            this.Controls.Add(this.picOyuncu);
            this.Controls.Add(this.picAltin);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "TekrarForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gölge - Son Oyunu İzle";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TekrarForm_FormClosing);
            this.Load += new System.EventHandler(this.TekrarForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picOyuncu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAltin)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Button btnBastan;
        private System.Windows.Forms.Button btnHiz;
        private System.Windows.Forms.Label lblUstBar;
        private System.Windows.Forms.PictureBox picOyuncu;
        private System.Windows.Forms.PictureBox picAltin;
        private System.Windows.Forms.Timer tmrTekrar;
    }
}
