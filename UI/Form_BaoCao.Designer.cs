namespace BTL_Nhom7_CNPM.UI
{
    partial class Form_BaoCao
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.panelSummary = new System.Windows.Forms.Panel();
            this.lblLoiNhuan = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblTongGiaVon = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            // KHAI BÁO SPLITCONTAINER MỚI
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.chartDoanhThuLoiNhuan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvBaoCao = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            this.panelSummary.SuspendLayout();
            // KHỞI TẠO SPLITCONTAINER
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThuLoiNhuan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnThongKe);
            this.panelTop.Controls.Add(this.dtpDenNgay);
            this.panelTop.Controls.Add(this.label2);
            this.panelTop.Controls.Add(this.dtpTuNgay);
            this.panelTop.Controls.Add(this.label1);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1264, 60);
            this.panelTop.TabIndex = 0;
            // 
            // btnThongKe, dtpDenNgay, label2, dtpTuNgay, label1 (Giữ nguyên)
            // ... (các control này không thay đổi) ...
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnThongKe.Location = new System.Drawing.Point(580, 15);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(120, 30);
            this.btnThongKe.TabIndex = 4;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(360, 18);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(180, 25);
            this.dtpDenNgay.TabIndex = 3;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label2.Location = new System.Drawing.Point(280, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 17);
            this.label2.TabIndex = 2;
            this.label2.Text = "Đến ngày:";
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(80, 18);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(180, 25);
            this.dtpTuNgay.TabIndex = 1;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label1.Location = new System.Drawing.Point(12, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Từ ngày:";
            // 
            // panelSummary
            // 
            this.panelSummary.Controls.Add(this.lblLoiNhuan);
            this.panelSummary.Controls.Add(this.label6);
            this.panelSummary.Controls.Add(this.lblTongGiaVon);
            this.panelSummary.Controls.Add(this.label5);
            this.panelSummary.Controls.Add(this.lblTongDoanhThu);
            this.panelSummary.Controls.Add(this.label3);
            this.panelSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSummary.Location = new System.Drawing.Point(0, 60);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Size = new System.Drawing.Size(1264, 80);
            this.panelSummary.TabIndex = 1;
            //
            // lblLoiNhuan, label6, lblTongGiaVon, label5, lblTongDoanhThu, label3 (Giữ nguyên)
            // ... (các control này không thay đổi) ...
            this.lblLoiNhuan.AutoSize = true;
            this.lblLoiNhuan.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblLoiNhuan.ForeColor = System.Drawing.Color.Green;
            this.lblLoiNhuan.Location = new System.Drawing.Point(870, 40);
            this.lblLoiNhuan.Name = "lblLoiNhuan";
            this.lblLoiNhuan.Size = new System.Drawing.Size(56, 25);
            this.lblLoiNhuan.TabIndex = 5;
            this.lblLoiNhuan.Text = "0 đ";
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(871, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(110, 21);
            this.label6.TabIndex = 4;
            this.label6.Text = "LỢI NHUẬN";
            this.lblTongGiaVon.AutoSize = true;
            this.lblTongGiaVon.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTongGiaVon.ForeColor = System.Drawing.Color.Red;
            this.lblTongGiaVon.Location = new System.Drawing.Point(470, 40);
            this.lblTongGiaVon.Name = "lblTongGiaVon";
            this.lblTongGiaVon.Size = new System.Drawing.Size(56, 25);
            this.lblTongGiaVon.TabIndex = 3;
            this.lblTongGiaVon.Text = "0 đ";
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(471, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(155, 21);
            this.label5.TabIndex = 2;
            this.label5.Text = "TỔNG GIÁ VỐN";
            this.lblTongDoanhThu.AutoSize = true;
            this.lblTongDoanhThu.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTongDoanhThu.ForeColor = System.Drawing.Color.Blue;
            this.lblTongDoanhThu.Location = new System.Drawing.Point(70, 40);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(56, 25);
            this.lblTongDoanhThu.TabIndex = 1;
            this.lblTongDoanhThu.Text = "0 đ";
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(71, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(161, 21);
            this.label3.TabIndex = 0;
            this.label3.Text = "TỔNG DOANH THU";
            // 
            // splitContainerMain
            // 
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill; // Đặt Dock = Fill
            this.splitContainerMain.Location = new System.Drawing.Point(0, 140);
            this.splitContainerMain.Name = "splitContainerMain";
            this.splitContainerMain.Orientation = System.Windows.Forms.Orientation.Horizontal; // Chia theo chiều ngang
            // 
            // splitContainerMain.Panel1
            // 
            this.splitContainerMain.Panel1.Controls.Add(this.chartDoanhThuLoiNhuan); // Chứa biểu đồ
            // 
            // splitContainerMain.Panel2
            // 
            this.splitContainerMain.Panel2.Controls.Add(this.dgvBaoCao); // Chứa bảng dữ liệu
            this.splitContainerMain.Size = new System.Drawing.Size(1264, 621);
            this.splitContainerMain.SplitterDistance = 350; // Chiều cao ban đầu của panel trên
            this.splitContainerMain.TabIndex = 4;
            // 
            // chartDoanhThuLoiNhuan
            // 
            chartArea1.Name = "ChartArea1";
            this.chartDoanhThuLoiNhuan.ChartAreas.Add(chartArea1);
            this.chartDoanhThuLoiNhuan.Dock = System.Windows.Forms.DockStyle.Fill; // Chart lấp đầy panel trên
            legend1.Name = "Legend1";
            this.chartDoanhThuLoiNhuan.Legends.Add(legend1);
            this.chartDoanhThuLoiNhuan.Location = new System.Drawing.Point(0, 0);
            this.chartDoanhThuLoiNhuan.Name = "chartDoanhThuLoiNhuan";
            this.chartDoanhThuLoiNhuan.Size = new System.Drawing.Size(1264, 350);
            this.chartDoanhThuLoiNhuan.TabIndex = 2;
            this.chartDoanhThuLoiNhuan.Text = "chart1";
            // 
            // dgvBaoCao
            // 
            this.dgvBaoCao.AllowUserToAddRows = false;
            this.dgvBaoCao.AllowUserToDeleteRows = false;
            this.dgvBaoCao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBaoCao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dgvBaoCao.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBaoCao.Dock = System.Windows.Forms.DockStyle.Fill; // DataGridView lấp đầy panel dưới
            this.dgvBaoCao.Location = new System.Drawing.Point(0, 0);
            this.dgvBaoCao.Name = "dgvBaoCao";
            this.dgvBaoCao.ReadOnly = true;
            this.dgvBaoCao.Size = new System.Drawing.Size(1264, 267);
            this.dgvBaoCao.TabIndex = 3;
            // 
            // Form_BaoCaoDoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 761);
            // THÊM SPLITCONTAINER VÀO FORM
            this.Controls.Add(this.splitContainerMain);
            this.Controls.Add(this.panelSummary);
            this.Controls.Add(this.panelTop);
            this.Name = "Form_BaoCaoDoanhThu";
            this.Text = "Báo cáo Doanh thu - Lợi nhuận";
            this.Load += new System.EventHandler(this.Form_BaoCaoDoanhThu_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            // CÀI ĐẶT CHO SPLITCONTAINER
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThuLoiNhuan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelSummary;
        private System.Windows.Forms.Label lblTongDoanhThu;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblLoiNhuan;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblTongGiaVon;
        private System.Windows.Forms.Label label5;
        // KHAI BÁO BIẾN CHO SPLITCONTAINER
        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoanhThuLoiNhuan;
        private System.Windows.Forms.DataGridView dgvBaoCao;
    }
}