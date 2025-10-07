using System;
using System.Windows.Forms;
using BTL_Nhom7_CNPM.DAO;
using BTL_Nhom7_CNPM.Model;

namespace BTL_Nhom7_CNPM.UI
{
    public partial class Form_QLKhachHang : Form
    {
        private bool isAdding = false;
        private bool isEditing = false;

        public Form_QLKhachHang()
        {
            InitializeComponent();
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;
        }

        private void Form_QLKhachHang_Load(object sender, EventArgs e)
        {
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                dgvKhachHang.DataSource = KhachHangDAO.GetKhachHangList();
                dgvKhachHang.Columns["MaKH"].HeaderText = "Mã khách hàng";
                dgvKhachHang.Columns["HoTenKH"].HeaderText = "Họ tên";
                dgvKhachHang.Columns["SoDienThoaiKH"].HeaderText = "Số điện thoại";
                dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa chỉ";
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi");
            }
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            isAdding = true;
            isEditing = false;
            EnableFields(true);
            ClearFields();
            UpdateButtonState();
            txtMaKH.Text = KhachHangDAO.GenerateMaKH();
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Thông báo");
                return;
            }
            isEditing = true;
            isAdding = false;
            EnableFields(true);
            UpdateButtonState();
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtHoTen.Text) || string.IsNullOrEmpty(txtSoDienThoai.Text))
            {
                MessageBox.Show("Họ tên và Số điện thoại không được để trống.", "Lỗi");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc chắn muốn lưu?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                KhachHang kh = new KhachHang
                {
                    MaKH = txtMaKH.Text.Trim(),
                    HoTenKH = txtHoTen.Text.Trim(),
                    SoDienThoaiKH = txtSoDienThoai.Text.Trim(),
                    DiaChi = txtDiaChi.Text.Trim()
                };

                try
                {
                    if (isAdding)
                    {
                        if (KhachHangDAO.IsMaKHExists(kh.MaKH))
                        {
                            MessageBox.Show("Mã khách hàng đã tồn tại.", "Lỗi");
                            return;
                        }
                        KhachHangDAO.AddKhachHang(kh);
                    }
                    else if (isEditing)
                    {
                        KhachHangDAO.UpdateKhachHang(kh);
                    }
                    LoadData();
                    MessageBox.Show("Lưu thành công.", "Thông báo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi");
                }
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa.", "Thông báo");
                return;
            }
            var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    KhachHangDAO.DeleteKhachHang(txtMaKH.Text);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa dữ liệu: " + ex.Message, "Lỗi");
                }
            }
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (isAdding || isEditing) return;
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                txtMaKH.Text = row.Cells["MaKH"].Value?.ToString();
                txtHoTen.Text = row.Cells["HoTenKH"].Value?.ToString();
                txtSoDienThoai.Text = row.Cells["SoDienThoaiKH"].Value?.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
            }
        }

        private void btn_nhaplai_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btn_huy_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void EnableFields(bool enable)
        {
            txtMaKH.Enabled = false;
            txtHoTen.Enabled = enable;
            txtSoDienThoai.Enabled = enable;
            txtDiaChi.Enabled = enable;
        }

        private void ClearFields()
        {
            txtMaKH.Clear();
            txtHoTen.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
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
        }
    }
}