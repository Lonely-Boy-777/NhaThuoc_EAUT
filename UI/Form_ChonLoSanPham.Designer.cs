namespace BTL_Nhom7_CNPM.UI // Hoặc namespace của bạn
{
    partial class Form_ChonLoSanPham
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
            this.lblTenSanPham = new System.Windows.Forms.Label();
            this.dgvDanhSachLo = new System.Windows.Forms.DataGridView();
            this.numSoLuongBan = new System.Windows.Forms.NumericUpDown();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachLo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuongBan)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTenSanPham
            // 
            this.lblTenSanPham.AutoSize = true;
            this.lblTenSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenSanPham.Location = new System.Drawing.Point(12, 9);
            this.lblTenSanPham.Name = "lblTenSanPham";
            this.lblTenSanPham.Size = new System.Drawing.Size(262, 25);
            this.lblTenSanPham.TabIndex = 0;
            this.lblTenSanPham.Text = "Chọn lô cho sản phẩm: ...";
            // 
            // dgvDanhSachLo
            // 
            this.dgvDanhSachLo.AllowUserToAddRows = false;
            this.dgvDanhSachLo.AllowUserToDeleteRows = false;
            this.dgvDanhSachLo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDanhSachLo.Location = new System.Drawing.Point(17, 47);
            this.dgvDanhSachLo.MultiSelect = false;
            this.dgvDanhSachLo.Name = "dgvDanhSachLo";
            this.dgvDanhSachLo.ReadOnly = true;
            this.dgvDanhSachLo.RowHeadersWidth = 62;
            this.dgvDanhSachLo.RowTemplate.Height = 28;
            this.dgvDanhSachLo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhSachLo.Size = new System.Drawing.Size(771, 280);
            this.dgvDanhSachLo.TabIndex = 1;
            // 
            // numSoLuongBan
            // 
            this.numSoLuongBan.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numSoLuongBan.Location = new System.Drawing.Point(170, 345);
            this.numSoLuongBan.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSoLuongBan.Name = "numSoLuongBan";
            this.numSoLuongBan.Size = new System.Drawing.Size(120, 30);
            this.numSoLuongBan.TabIndex = 2;
            this.numSoLuongBan.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(542, 345);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(120, 45);
            this.btnOK.TabIndex = 3;
            this.btnOK.Text = "Đồng ý";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(668, 345);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 45);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 347);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 25);
            this.label1.TabIndex = 5;
            this.label1.Text = "Số lượng bán:";
            // 
            // Form_ChonLoSanPham
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(800, 402);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.numSoLuongBan);
            this.Controls.Add(this.dgvDanhSachLo);
            this.Controls.Add(this.lblTenSanPham);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_ChonLoSanPham";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chọn Lô Sản Phẩm";
            this.Load += new System.EventHandler(this.Form_ChonLoSanPham_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachLo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuongBan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTenSanPham;
        private System.Windows.Forms.DataGridView dgvDanhSachLo;
        private System.Windows.Forms.NumericUpDown numSoLuongBan;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label1;
    }
}