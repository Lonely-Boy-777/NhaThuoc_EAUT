namespace BTL_Nhom7_CNPM.UI
{
    partial class Form_TruyXuatLoHang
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
            this.groupBoxInput = new System.Windows.Forms.GroupBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.txtMaLo = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxInfo = new System.Windows.Forms.GroupBox();
            this.lblHSD = new System.Windows.Forms.Label();
            this.lblNSX = new System.Windows.Forms.Label();
            this.lblSLNhap = new System.Windows.Forms.Label();
            this.lblNCC = new System.Windows.Forms.Label();
            this.lblTenSP = new System.Windows.Forms.Label();
            this.lblMaSP = new System.Windows.Forms.Label();
            this.groupBoxSales = new System.Windows.Forms.GroupBox();
            this.dgvLichSuBan = new System.Windows.Forms.DataGridView();
            this.groupBoxDestroy = new System.Windows.Forms.GroupBox();
            this.dgvLichSuHuy = new System.Windows.Forms.DataGridView();
            this.groupBoxSummary = new System.Windows.Forms.GroupBox();
            this.lblTonKho = new System.Windows.Forms.Label();
            this.lblTongHuy = new System.Windows.Forms.Label();
            this.lblTongBan = new System.Windows.Forms.Label();
            this.lblSLNhap_Sum = new System.Windows.Forms.Label();
            this.groupBoxInput.SuspendLayout();
            this.groupBoxInfo.SuspendLayout();
            this.groupBoxSales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSuBan)).BeginInit();
            this.groupBoxDestroy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSuHuy)).BeginInit();
            this.groupBoxSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxInput
            // 
            this.groupBoxInput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxInput.Controls.Add(this.btnTimKiem);
            this.groupBoxInput.Controls.Add(this.txtMaLo);
            this.groupBoxInput.Controls.Add(this.label1);
            this.groupBoxInput.Location = new System.Drawing.Point(12, 12);
            this.groupBoxInput.Name = "groupBoxInput";
            this.groupBoxInput.Size = new System.Drawing.Size(1234, 75);
            this.groupBoxInput.TabIndex = 0;
            this.groupBoxInput.TabStop = false;
            this.groupBoxInput.Text = "Tìm kiếm";
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(450, 27);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(120, 35);
            this.btnTimKiem.TabIndex = 2;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // txtMaLo
            // 
            this.txtMaLo.Location = new System.Drawing.Point(100, 32);
            this.txtMaLo.Name = "txtMaLo";
            this.txtMaLo.Size = new System.Drawing.Size(320, 26);
            this.txtMaLo.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã Lô:";
            // 
            // groupBoxInfo
            // 
            this.groupBoxInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxInfo.Controls.Add(this.lblHSD);
            this.groupBoxInfo.Controls.Add(this.lblNSX);
            this.groupBoxInfo.Controls.Add(this.lblSLNhap);
            this.groupBoxInfo.Controls.Add(this.lblNCC);
            this.groupBoxInfo.Controls.Add(this.lblTenSP);
            this.groupBoxInfo.Controls.Add(this.lblMaSP);
            this.groupBoxInfo.Location = new System.Drawing.Point(12, 93);
            this.groupBoxInfo.Name = "groupBoxInfo";
            this.groupBoxInfo.Size = new System.Drawing.Size(1234, 100);
            this.groupBoxInfo.TabIndex = 1;
            this.groupBoxInfo.TabStop = false;
            this.groupBoxInfo.Text = "Thông tin chung của lô";
            // 
            // lblHSD
            // 
            this.lblHSD.AutoSize = true;
            this.lblHSD.Location = new System.Drawing.Point(830, 65);
            this.lblHSD.Name = "lblHSD";
            this.lblHSD.Size = new System.Drawing.Size(112, 20);
            this.lblHSD.TabIndex = 5;
            this.lblHSD.Text = "Hạn sử dụng: ";
            // 
            // lblNSX
            // 
            this.lblNSX.AutoSize = true;
            this.lblNSX.Location = new System.Drawing.Point(830, 30);
            this.lblNSX.Name = "lblNSX";
            this.lblNSX.Size = new System.Drawing.Size(116, 20);
            this.lblNSX.TabIndex = 4;
            this.lblNSX.Text = "Ngày sản xuất: ";
            // 
            // lblSLNhap
            // 
            this.lblSLNhap.AutoSize = true;
            this.lblSLNhap.Location = new System.Drawing.Point(426, 65);
            this.lblSLNhap.Name = "lblSLNhap";
            this.lblSLNhap.Size = new System.Drawing.Size(122, 20);
            this.lblSLNhap.TabIndex = 3;
            this.lblSLNhap.Text = "Số lượng nhập: ";
            // 
            // lblNCC
            // 
            this.lblNCC.AutoSize = true;
            this.lblNCC.Location = new System.Drawing.Point(426, 30);
            this.lblNCC.Name = "lblNCC";
            this.lblNCC.Size = new System.Drawing.Size(111, 20);
            this.lblNCC.TabIndex = 2;
            this.lblNCC.Text = "Nhà cung cấp: ";
            // 
            // lblTenSP
            // 
            this.lblTenSP.AutoSize = true;
            this.lblTenSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenSP.Location = new System.Drawing.Point(20, 65);
            this.lblTenSP.Name = "lblTenSP";
            this.lblTenSP.Size = new System.Drawing.Size(131, 20);
            this.lblTenSP.TabIndex = 1;
            this.lblTenSP.Text = "Tên sản phẩm: ";
            // 
            // lblMaSP
            // 
            this.lblMaSP.AutoSize = true;
            this.lblMaSP.Location = new System.Drawing.Point(20, 30);
            this.lblMaSP.Name = "lblMaSP";
            this.lblMaSP.Size = new System.Drawing.Size(66, 20);
            this.lblMaSP.TabIndex = 0;
            this.lblMaSP.Text = "Mã SP: ";
            // 
            // groupBoxSales
            // 
            this.groupBoxSales.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBoxSales.Controls.Add(this.dgvLichSuBan);
            this.groupBoxSales.Location = new System.Drawing.Point(12, 199);
            this.groupBoxSales.Name = "groupBoxSales";
            this.groupBoxSales.Size = new System.Drawing.Size(610, 451);
            this.groupBoxSales.TabIndex = 2;
            this.groupBoxSales.TabStop = false;
            this.groupBoxSales.Text = "Lịch sử xuất bán";
            // 
            // dgvLichSuBan
            // 
            this.dgvLichSuBan.AllowUserToAddRows = false;
            this.dgvLichSuBan.AllowUserToDeleteRows = false;
            this.dgvLichSuBan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLichSuBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLichSuBan.Location = new System.Drawing.Point(3, 22);
            this.dgvLichSuBan.Name = "dgvLichSuBan";
            this.dgvLichSuBan.ReadOnly = true;
            this.dgvLichSuBan.RowHeadersWidth = 62;
            this.dgvLichSuBan.Size = new System.Drawing.Size(604, 426);
            this.dgvLichSuBan.TabIndex = 0;
            // 
            // groupBoxDestroy
            // 
            this.groupBoxDestroy.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxDestroy.Controls.Add(this.dgvLichSuHuy);
            this.groupBoxDestroy.Location = new System.Drawing.Point(628, 199);
            this.groupBoxDestroy.Name = "groupBoxDestroy";
            this.groupBoxDestroy.Size = new System.Drawing.Size(618, 250);
            this.groupBoxDestroy.TabIndex = 3;
            this.groupBoxDestroy.TabStop = false;
            this.groupBoxDestroy.Text = "Lịch sử hủy hàng";
            // 
            // dgvLichSuHuy
            // 
            this.dgvLichSuHuy.AllowUserToAddRows = false;
            this.dgvLichSuHuy.AllowUserToDeleteRows = false;
            this.dgvLichSuHuy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLichSuHuy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLichSuHuy.Location = new System.Drawing.Point(3, 22);
            this.dgvLichSuHuy.Name = "dgvLichSuHuy";
            this.dgvLichSuHuy.ReadOnly = true;
            this.dgvLichSuHuy.RowHeadersWidth = 62;
            this.dgvLichSuHuy.Size = new System.Drawing.Size(612, 225);
            this.dgvLichSuHuy.TabIndex = 0;
            // 
            // groupBoxSummary
            // 
            this.groupBoxSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxSummary.Controls.Add(this.lblTonKho);
            this.groupBoxSummary.Controls.Add(this.lblTongHuy);
            this.groupBoxSummary.Controls.Add(this.lblTongBan);
            this.groupBoxSummary.Controls.Add(this.lblSLNhap_Sum);
            this.groupBoxSummary.Location = new System.Drawing.Point(628, 455);
            this.groupBoxSummary.Name = "groupBoxSummary";
            this.groupBoxSummary.Size = new System.Drawing.Size(618, 195);
            this.groupBoxSummary.TabIndex = 4;
            this.groupBoxSummary.TabStop = false;
            this.groupBoxSummary.Text = "Tóm tắt tồn kho";
            // 
            // lblTonKho
            // 
            this.lblTonKho.AutoSize = true;
            this.lblTonKho.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTonKho.Location = new System.Drawing.Point(20, 150);
            this.lblTonKho.Name = "lblTonKho";
            this.lblTonKho.Size = new System.Drawing.Size(183, 25);
            this.lblTonKho.TabIndex = 3;
            this.lblTonKho.Text = "Tồn kho hiện tại: ";
            // 
            // lblTongHuy
            // 
            this.lblTongHuy.AutoSize = true;
            this.lblTongHuy.Location = new System.Drawing.Point(20, 110);
            this.lblTongHuy.Name = "lblTongHuy";
            this.lblTongHuy.Size = new System.Drawing.Size(161, 20);
            this.lblTongHuy.TabIndex = 2;
            this.lblTongHuy.Text = "Tổng số lượng đã hủy: ";
            // 
            // lblTongBan
            // 
            this.lblTongBan.AutoSize = true;
            this.lblTongBan.Location = new System.Drawing.Point(20, 70);
            this.lblTongBan.Name = "lblTongBan";
            this.lblTongBan.Size = new System.Drawing.Size(164, 20);
            this.lblTongBan.TabIndex = 1;
            this.lblTongBan.Text = "Tổng số lượng đã bán: ";
            // 
            // lblSLNhap_Sum
            // 
            this.lblSLNhap_Sum.AutoSize = true;
            this.lblSLNhap_Sum.Location = new System.Drawing.Point(20, 30);
            this.lblSLNhap_Sum.Name = "lblSLNhap_Sum";
            this.lblSLNhap_Sum.Size = new System.Drawing.Size(187, 20);
            this.lblSLNhap_Sum.TabIndex = 0;
            this.lblSLNhap_Sum.Text = "Số lượng nhập ban đầu: ";
            // 
            // Form_TruyXuatLoHang
            // 
            this.AcceptButton = this.btnTimKiem;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1258, 664);
            this.Controls.Add(this.groupBoxSummary);
            this.Controls.Add(this.groupBoxDestroy);
            this.Controls.Add(this.groupBoxSales);
            this.Controls.Add(this.groupBoxInfo);
            this.Controls.Add(this.groupBoxInput);
            this.Name = "Form_TruyXuatLoHang";
            this.Text = "Truy xuất nguồn gốc lô hàng";
            this.groupBoxInput.ResumeLayout(false);
            this.groupBoxInput.PerformLayout();
            this.groupBoxInfo.ResumeLayout(false);
            this.groupBoxInfo.PerformLayout();
            this.groupBoxSales.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSuBan)).EndInit();
            this.groupBoxDestroy.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSuHuy)).EndInit();
            this.groupBoxSummary.ResumeLayout(false);
            this.groupBoxSummary.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxInput;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.TextBox txtMaLo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBoxInfo;
        private System.Windows.Forms.Label lblHSD;
        private System.Windows.Forms.Label lblNSX;
        private System.Windows.Forms.Label lblSLNhap;
        private System.Windows.Forms.Label lblNCC;
        private System.Windows.Forms.Label lblTenSP;
        private System.Windows.Forms.Label lblMaSP;
        private System.Windows.Forms.GroupBox groupBoxSales;
        private System.Windows.Forms.DataGridView dgvLichSuBan;
        private System.Windows.Forms.GroupBox groupBoxDestroy;
        private System.Windows.Forms.DataGridView dgvLichSuHuy;
        private System.Windows.Forms.GroupBox groupBoxSummary;
        private System.Windows.Forms.Label lblTonKho;
        private System.Windows.Forms.Label lblTongHuy;
        private System.Windows.Forms.Label lblTongBan;
        private System.Windows.Forms.Label lblSLNhap_Sum;
    }
}