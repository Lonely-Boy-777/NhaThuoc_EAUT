using System;
using System.Windows.Forms;
using BTL_Nhom7_CNPM.DAO;
using BTL_Nhom7_CNPM.Model;
using System.Collections.Generic;

namespace BTL_Nhom7_CNPM
{
    public partial class Form_QLSanPham : Form
    {
        private bool isAdding = false;
        private bool isEditing = false;

        public Form_QLSanPham()
        {
            InitializeComponent();
            dgv_sanpham.CellClick += dgv_sanpham_CellClick;
        }

        private void Form_QLSanPham_Load(object sender, EventArgs e)
        {
            try
            {
                var donViTinhList = SanPhamDAO.GetDistinctDonViTinh();
                cboDonViTinh.DataSource = donViTinhList;

                cboPhanLoai.Items.Clear();
                cboPhanLoai.Items.Add("Không kê đơn (OTC)");
                cboPhanLoai.Items.Add("Kê đơn (Rx)");

                dgv_sanpham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                dgv_sanpham.DataSource = SanPhamDAO.GetSanPhamList();
                dgv_sanpham.Columns["MaSP"].HeaderText = "Mã sản phẩm";
                dgv_sanpham.Columns["TenSP"].HeaderText = "Tên sản phẩm";
                dgv_sanpham.Columns["GiaBan"].HeaderText = "Giá bán";
                dgv_sanpham.Columns["PhanLoai"].HeaderText = "Phân Loại";
                dgv_sanpham.Columns["DonViTinh"].HeaderText = "Đơn Vị Tính";
                dgv_sanpham.Columns["SoLuongTonKho"].HeaderText = "Tồn Kho";

                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lại dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            isAdding = true;
            isEditing = false;

            // 1. Xóa dữ liệu cũ trên các trường nhập liệu
            ClearFields();

            // 2. Mở các trường để cho phép nhập liệu
            EnableFields(true);

            // ---- NEW: Thêm cơ chế tự chọn giá trị mặc định ----
            cboPhanLoai.Text = "Không kê đơn (OTC)";
            cboDonViTinh.Text = "Hộp";

            // 3. Tự động tạo mã sản phẩm mới
            txt_maSP.Text = SanPhamDAO.GenerateMaSP();

            // 4. Cập nhật lại trạng thái các nút chức năng
            UpdateButtonState();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            // Cơ chế kiểm tra đã chọn sản phẩm hay chưa
            if (string.IsNullOrEmpty(txt_maSP.Text))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm từ danh sách để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isEditing = true;
            isAdding = false;
            EnableFields(true);
            UpdateButtonState();
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            string maSP = txt_maSP.Text.Trim();
            if (string.IsNullOrEmpty(maSP))
            {
                MessageBox.Show("Mã sản phẩm không được để trống.", "Lỗi");
                return;
            }
            if (string.IsNullOrEmpty(txt_tenSP.Text.Trim()))
            {
                MessageBox.Show("Tên sản phẩm không được để trống.", "Lỗi");
                return;
            }

            var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn lưu?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                SanPham sp = new SanPham
                {
                    MaSP = maSP,
                    TenSP = txt_tenSP.Text.Trim(),
                    GiaBan = decimal.TryParse(txt_giaban.Text.Trim(), out decimal giaBan) ? giaBan : 0,
                    PhanLoai = cboPhanLoai.Text,
                    DonViTinh = cboDonViTinh.Text.Trim()
                };

                try
                {
                    if (isAdding)
                    {
                        if (SanPhamDAO.IsMaSPExists(maSP))
                        {
                            MessageBox.Show("Mã sản phẩm đã tồn tại.", "Lỗi");
                            return;
                        }
                        SanPhamDAO.AddSanPham(sp);
                        MessageBox.Show("Thêm sản phẩm thành công.", "Thông báo");
                    }
                    else if (isEditing)
                    {
                        SanPhamDAO.UpdateSanPham(sp);
                        MessageBox.Show("Cập nhật sản phẩm thành công.", "Thông báo");
                    }
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi");
                }
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            string maSP = txt_maSP.Text.Trim();
            if (string.IsNullOrEmpty(maSP))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa từ bảng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    SanPhamDAO.DeleteSanPham(maSP);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgv_sanpham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (isAdding || isEditing)
            {
                return; // Không cho chọn dòng khác khi đang thêm/sửa
            }

            // Kiểm tra xem có click vào một dòng hợp lệ không (không phải header và không phải dòng trống cuối cùng)
            if (e.RowIndex >= 0 && !dgv_sanpham.Rows[e.RowIndex].IsNewRow)
            {
                DataGridViewRow row = dgv_sanpham.Rows[e.RowIndex];
                txt_maSP.Text = row.Cells["MaSP"].Value?.ToString();
                txt_tenSP.Text = row.Cells["TenSP"].Value?.ToString();
                txt_giaban.Text = row.Cells["GiaBan"].Value?.ToString();
                cboPhanLoai.Text = row.Cells["PhanLoai"].Value?.ToString();
                cboDonViTinh.Text = row.Cells["DonViTinh"].Value?.ToString();
                txt_tonkho.Text = row.Cells["SoLuongTonKho"].Value?.ToString();
            }
        }

        private void btn_nhaplai_Click(object sender, EventArgs e)
        {
            if (isAdding || isEditing)
            {
                ClearFields();
                if (isAdding)
                {
                    txt_maSP.Text = SanPhamDAO.GenerateMaSP();
                    // Đặt lại giá trị mặc định nếu người dùng xóa đi
                    cboPhanLoai.Text = "Không kê đơn (OTC)";
                    cboDonViTinh.Text = "Hộp";
                }
            }
        }

        private void btn_huy_Click(object sender, EventArgs e)
        {
            var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn hủy bỏ thao tác hiện tại?", "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                LoadData();
            }
        }

        private void EnableFields(bool enable)
        {
            txt_maSP.Enabled = false;
            txt_tenSP.Enabled = enable;
            txt_giaban.Enabled = enable;
            cboPhanLoai.Enabled = enable;
            cboDonViTinh.Enabled = enable;
            txt_tonkho.Enabled = false;
        }



        private void ClearFields()
        {
            if (!isEditing) txt_maSP.Clear();
            txt_tenSP.Clear();
            txt_giaban.Clear();
            txt_tonkho.Clear();
            cboPhanLoai.SelectedIndex = -1;
            cboPhanLoai.Text = "";
            cboDonViTinh.SelectedIndex = -1;
            cboDonViTinh.Text = "";
        }

        private void ResetForm()
        {
            ClearFields();
            EnableFields(false);
            isAdding = false;
            isEditing = false;
            UpdateButtonState();
        }

        private void UpdateButtonState()
        {
            btn_them.Enabled = !isAdding && !isEditing;
            btn_sua.Enabled = !isAdding && !isEditing;
            btn_xoa.Enabled = !isAdding && !isEditing;
            btn_luu.Enabled = isAdding || isEditing;
            btn_huy.Enabled = isAdding || isEditing;
            btn_nhaplai.Enabled = isAdding || isEditing;
        }
    }
}