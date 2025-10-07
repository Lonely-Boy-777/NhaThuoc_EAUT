namespace BTL_Nhom7_CNPM.UI
{
    partial class ForrmHanSuDung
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
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.dgv_HSD = new System.Windows.Forms.DataGridView();
            this.cbo_Loc = new System.Windows.Forms.ComboBox();
            this.lblLocTheo = new System.Windows.Forms.Label();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panelDetails = new System.Windows.Forms.Panel();
            this.lblNoResults = new System.Windows.Forms.Label();
            this.groupBoxActions = new System.Windows.Forms.GroupBox();
            this.btn_ChuyenHangHuy = new System.Windows.Forms.Button();
            this.groupBoxInfo = new System.Windows.Forms.GroupBox();
            this.lbl_Info_TongTon = new System.Windows.Forms.Label();
            this.lbl_Info_MaSP = new System.Windows.Forms.Label();
            this.lbl_Info_TenSP = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_HSD)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panelDetails.SuspendLayout();
            this.groupBoxActions.SuspendLayout();
            this.groupBoxInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvSanPham
            // 
            this.dgvSanPham.AllowUserToAddRows = false;
            this.dgvSanPham.AllowUserToDeleteRows = false;
            this.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSanPham.Location = new System.Drawing.Point(0, 0);
            this.dgvSanPham.MultiSelect = false;
            this.dgvSanPham.Name = "dgvSanPham";
            this.dgvSanPham.ReadOnly = true;
            this.dgvSanPham.RowHeadersWidth = 62;
            this.dgvSanPham.RowTemplate.Height = 28;
            this.dgvSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSanPham.Size = new System.Drawing.Size(410, 599);
            this.dgvSanPham.TabIndex = 0;
            // 
            // dgv_HSD
            // 
            this.dgv_HSD.AllowUserToAddRows = false;
            this.dgv_HSD.AllowUserToDeleteRows = false;
            this.dgv_HSD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_HSD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_HSD.Location = new System.Drawing.Point(0, 0);
            this.dgv_HSD.MultiSelect = false;
            this.dgv_HSD.Name = "dgv_HSD";
            this.dgv_HSD.ReadOnly = true;
            this.dgv_HSD.RowHeadersWidth = 62;
            this.dgv_HSD.RowTemplate.Height = 28;
            this.dgv_HSD.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_HSD.Size = new System.Drawing.Size(811, 400);
            this.dgv_HSD.TabIndex = 1;
            // 
            // cbo_Loc
            // 
            this.cbo_Loc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbo_Loc.FormattingEnabled = true;
            this.cbo_Loc.Location = new System.Drawing.Point(123, 12);
            this.cbo_Loc.Name = "cbo_Loc";
            this.cbo_Loc.Size = new System.Drawing.Size(285, 28);
            this.cbo_Loc.TabIndex = 1;
            // 
            // lblLocTheo
            // 
            this.lblLocTheo.AutoSize = true;
            this.lblLocTheo.Location = new System.Drawing.Point(12, 15);
            this.lblLocTheo.Name = "lblLocTheo";
            this.lblLocTheo.Size = new System.Drawing.Size(100, 20);
            this.lblLocTheo.TabIndex = 2;
            this.lblLocTheo.Text = "Lọc HSD Lô:";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(12, 51);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.dgvSanPham);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.panelDetails);
            this.splitContainer1.Panel2.Controls.Add(this.groupBoxActions);
            this.splitContainer1.Panel2.Controls.Add(this.groupBoxInfo);
            this.splitContainer1.Size = new System.Drawing.Size(1225, 599);
            this.splitContainer1.SplitterDistance = 410;
            this.splitContainer1.TabIndex = 3;
            // 
            // panelDetails
            // 
            this.panelDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelDetails.Controls.Add(this.lblNoResults);
            this.panelDetails.Controls.Add(this.dgv_HSD);
            this.panelDetails.Location = new System.Drawing.Point(0, 102);
            this.panelDetails.Name = "panelDetails";
            this.panelDetails.Size = new System.Drawing.Size(811, 400);
            this.panelDetails.TabIndex = 4;
            // 
            // lblNoResults
            // 
            this.lblNoResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNoResults.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoResults.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblNoResults.Location = new System.Drawing.Point(0, 0);
            this.lblNoResults.Name = "lblNoResults";
            this.lblNoResults.Size = new System.Drawing.Size(811, 400);
            this.lblNoResults.TabIndex = 2;
            this.lblNoResults.Text = "Không tìm thấy lô hàng phù hợp.";
            this.lblNoResults.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNoResults.Visible = false;
            // 
            // groupBoxActions
            // 
            this.groupBoxActions.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxActions.Controls.Add(this.btn_ChuyenHangHuy);
            this.groupBoxActions.Location = new System.Drawing.Point(3, 508);
            this.groupBoxActions.Name = "groupBoxActions";
            this.groupBoxActions.Size = new System.Drawing.Size(804, 88);
            this.groupBoxActions.TabIndex = 3;
            this.groupBoxActions.TabStop = false;
            this.groupBoxActions.Text = "Chức năng";
            // 
            // btn_ChuyenHangHuy
            // 
            this.btn_ChuyenHangHuy.Location = new System.Drawing.Point(11, 25);
            this.btn_ChuyenHangHuy.Name = "btn_ChuyenHangHuy";
            this.btn_ChuyenHangHuy.Size = new System.Drawing.Size(200, 45);
            this.btn_ChuyenHangHuy.TabIndex = 0;
            this.btn_ChuyenHangHuy.Text = "Huỷ hàng";
            this.btn_ChuyenHangHuy.UseVisualStyleBackColor = true;
            this.btn_ChuyenHangHuy.Click += new System.EventHandler(this.btn_ChuyenHangHuy_Click);
            // 
            // groupBoxInfo
            // 
            this.groupBoxInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxInfo.Controls.Add(this.lbl_Info_TongTon);
            this.groupBoxInfo.Controls.Add(this.lbl_Info_MaSP);
            this.groupBoxInfo.Controls.Add(this.lbl_Info_TenSP);
            this.groupBoxInfo.Location = new System.Drawing.Point(3, 3);
            this.groupBoxInfo.Name = "groupBoxInfo";
            this.groupBoxInfo.Size = new System.Drawing.Size(804, 99);
            this.groupBoxInfo.TabIndex = 2;
            this.groupBoxInfo.TabStop = false;
            this.groupBoxInfo.Text = "Thông tin sản phẩm";
            // 
            // lbl_Info_TongTon
            // 
            this.lbl_Info_TongTon.AutoSize = true;
            this.lbl_Info_TongTon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Info_TongTon.Location = new System.Drawing.Point(7, 65);
            this.lbl_Info_TongTon.Name = "lbl_Info_TongTon";
            this.lbl_Info_TongTon.Size = new System.Drawing.Size(92, 22);
            this.lbl_Info_TongTon.TabIndex = 2;
            this.lbl_Info_TongTon.Text = "Tổng tồn: ";
            // 
            // lbl_Info_MaSP
            // 
            this.lbl_Info_MaSP.AutoSize = true;
            this.lbl_Info_MaSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Info_MaSP.Location = new System.Drawing.Point(551, 30);
            this.lbl_Info_MaSP.Name = "lbl_Info_MaSP";
            this.lbl_Info_MaSP.Size = new System.Drawing.Size(73, 22);
            this.lbl_Info_MaSP.TabIndex = 1;
            this.lbl_Info_MaSP.Text = "Mã SP: ";
            // 
            // lbl_Info_TenSP
            // 
            this.lbl_Info_TenSP.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Info_TenSP.Location = new System.Drawing.Point(6, 30);
            this.lbl_Info_TenSP.Name = "lbl_Info_TenSP";
            this.lbl_Info_TenSP.Size = new System.Drawing.Size(539, 25);
            this.lbl_Info_TenSP.TabIndex = 0;
            this.lbl_Info_TenSP.Text = "Tên sản phẩm: ";
            // 
            // ForrmHanSuDung
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 662);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.lblLocTheo);
            this.Controls.Add(this.cbo_Loc);
            this.Name = "ForrmHanSuDung";
            this.Text = "Quản lý tồn kho";
            this.Load += new System.EventHandler(this.ForrmHanSuDung_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_HSD)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panelDetails.ResumeLayout(false);
            this.groupBoxActions.ResumeLayout(false);
            this.groupBoxInfo.ResumeLayout(false);
            this.groupBoxInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.DataGridView dgv_HSD;
        private System.Windows.Forms.ComboBox cbo_Loc;
        private System.Windows.Forms.Label lblLocTheo;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBoxInfo;
        private System.Windows.Forms.Label lbl_Info_TongTon;
        private System.Windows.Forms.Label lbl_Info_MaSP;
        private System.Windows.Forms.Label lbl_Info_TenSP;
        private System.Windows.Forms.GroupBox groupBoxActions;
        private System.Windows.Forms.Button btn_ChuyenHangHuy;
        private System.Windows.Forms.Panel panelDetails;
        private System.Windows.Forms.Label lblNoResults;
    }
}