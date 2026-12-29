namespace GolgeOyunu
{
    partial class SonucForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblSonuc = new System.Windows.Forms.Label();
            this.dgvSkorlar = new System.Windows.Forms.DataGridView();
            this.colPuan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSeviye = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSure = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSonuc
            // 
            this.lblSonuc.AutoSize = true;
            this.lblSonuc.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblSonuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(48)))), ((int)(((byte)(94)))));
            this.lblSonuc.Location = new System.Drawing.Point(12, 12);
            this.lblSonuc.Name = "lblSonuc";
            this.lblSonuc.Size = new System.Drawing.Size(60, 24);
            this.lblSonuc.TabIndex = 0;
            this.lblSonuc.Text = "Sonuç";
            // 
            // dgvSkorlar
            // 
            this.dgvSkorlar.AllowUserToAddRows = false;
            this.dgvSkorlar.AllowUserToDeleteRows = false;
            this.dgvSkorlar.AllowUserToResizeRows = false;
            this.dgvSkorlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSkorlar.BackgroundColor = System.Drawing.Color.White;
            this.dgvSkorlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSkorlar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPuan,
            this.colSeviye,
            this.colSure,
            this.colTarih});
            this.dgvSkorlar.Location = new System.Drawing.Point(12, 50);
            this.dgvSkorlar.Name = "dgvSkorlar";
            this.dgvSkorlar.ReadOnly = true;
            this.dgvSkorlar.RowHeadersVisible = false;
            this.dgvSkorlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSkorlar.Size = new System.Drawing.Size(364, 260);
            this.dgvSkorlar.TabIndex = 1;
            // 
            // colPuan
            // 
            this.colPuan.FillWeight = 70F;
            this.colPuan.HeaderText = "Puan";
            this.colPuan.Name = "colPuan";
            this.colPuan.ReadOnly = true;
            this.colPuan.Width = 70;
            // 
            // colSeviye
            // 
            this.colSeviye.FillWeight = 70F;
            this.colSeviye.HeaderText = "Seviye";
            this.colSeviye.Name = "colSeviye";
            this.colSeviye.ReadOnly = true;
            this.colSeviye.Width = 70;
            // 
            // colSure
            // 
            this.colSure.FillWeight = 80F;
            this.colSure.HeaderText = "Süre (sn)";
            this.colSure.Name = "colSure";
            this.colSure.ReadOnly = true;
            this.colSure.Width = 80;
            // 
            // colTarih
            // 
            this.colTarih.FillWeight = 150F;
            this.colTarih.HeaderText = "Tarih";
            this.colTarih.Name = "colTarih";
            this.colTarih.ReadOnly = true;
            this.colTarih.Width = 140;
            // 
            // chart1
            // 
            chartArea1.AxisX.Interval = 1D;
            chartArea1.AxisX.Title = "Oyun";
            chartArea1.AxisY.Title = "Puan";
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            this.chart1.Location = new System.Drawing.Point(390, 50);
            this.chart1.Name = "chart1";
            series1.BorderWidth = 2;
            series1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(84)))), ((int)(((byte)(204)))));
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.MarkerSize = 8;
            series1.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series1.Name = "Puan";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(380, 260);
            this.chart1.TabIndex = 2;
            this.chart1.Text = "chart1";
            // 
            // SonucForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(238)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(784, 326);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.dgvSkorlar);
            this.Controls.Add(this.lblSonuc);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SonucForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gölge - Sonuç";
            this.Load += new System.EventHandler(this.SonucForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkorlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSonuc;
        private System.Windows.Forms.DataGridView dgvSkorlar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPuan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSeviye;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSure;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTarih;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}
