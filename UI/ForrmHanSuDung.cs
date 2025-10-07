// File: UI/ForrmHanSuDung.cs (Phiên bản cuối cùng, hoàn chỉnh)
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BTL_Nhom7_CNPM.DAO;
using BTL_Nhom7_CNPM.Model;

namespace BTL_Nhom7_CNPM.UI
{
    public partial class ForrmHanSuDung : Form
    {
        // Danh sách đầy đủ tất cả các lô còn tồn kho, dùng làm nguồn dữ liệu chính
        private List<LoHangTonKho> danhSachTonKho = new List<LoHangTonKho>();
        // Cờ để chống lỗi lặp vô tận khi cập nhật DataGridView
        private bool isUpdatingGrids = false;

        public ForrmHanSuDung()
        {
            InitializeComponent();
        }

        private void ForrmHanSuDung_Load(object sender, EventArgs e)
        {
            try
            {
                SetupControls();
                LoadAllData();
                // Hiển thị dữ liệu lần đầu sau khi mọi thứ đã sẵn sàng
                UpdateMasterAndDetailGrids();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region === Setup & Data Loading ===

        // 1. Cài đặt các giá trị ban đầu và gán sự kiện cho Control
        private void SetupControls()
        {
            cbo_Loc.Items.Clear();
            cbo_Loc.Items.AddRange(new object[] { "Tất cả", "Đã hết hạn", "Sắp hết hạn (dưới 1 tháng)", "Sắp hết hạn (dưới 3 tháng)" });
            cbo_Loc.SelectedIndex = 0;

            // Gán sự kiện
            dgv_HSD.CellFormatting += dgv_HSD_CellFormatting;
            dgvSanPham.CellFormatting += dgvSanPham_CellFormatting; // Thêm sự kiện cho lưới tổng quan
            cbo_Loc.SelectedIndexChanged += cbo_Loc_SelectedIndexChanged;
            dgvSanPham.SelectionChanged += dgvSanPham_SelectionChanged;
        }

        // 2. Tải tất cả dữ liệu cần thiết vào bộ nhớ
        private void LoadAllData()
        {
            danhSachTonKho = HanSuDungDAO.GetAll();
            foreach (var item in danhSachTonKho)
            {
                item.TrangThai = TinhTrangHSD(item.HSD);
            }
        }

        #endregion

        #region === Event Handlers ===

        // 3. Sự kiện khi người dùng thay đổi bộ lọc HSD
        private void cbo_Loc_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateMasterAndDetailGrids();
        }

        // 4. Sự kiện khi người dùng chọn một sản phẩm ở lưới bên trái
        private void dgvSanPham_SelectionChanged(object sender, EventArgs e)
        {
            if (isUpdatingGrids) return; // Nếu đang trong quá trình cập nhật tự động thì bỏ qua

            UpdateInfoPanel();
            FilterAndDisplayDetailData();
        }

        // 5. Sự kiện nút "Chuyển hàng hủy"
        private void btn_ChuyenHangHuy_Click(object sender, EventArgs e)
        {
            if (dgv_HSD.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một lô hàng từ lưới chi tiết.", "Thông báo");
                return;
            }

            var selectedLot = dgv_HSD.CurrentRow.DataBoundItem as LoHangTonKho;
            if (selectedLot == null || selectedLot.SoLuongTon <= 0)
            {
                MessageBox.Show("Lô hàng không hợp lệ hoặc đã hết hàng.", "Thông báo");
                return;
            }

            var confirm = MessageBox.Show($"Bạn chắc chắn muốn hủy toàn bộ {selectedLot.SoLuongTon} sản phẩm của lô {selectedLot.MaCTNK}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    var hangHuy = new HangHuy
                    {
                        MaHangHuy = HangHuyDAO.GenerateNewMaHangHuy(),
                        MaSP = selectedLot.MaSP,
                        MaCTNK = selectedLot.MaCTNK,
                        SLHuy = selectedLot.SoLuongTon,
                        NgayHuy = DateTime.Now,
                        LyDoHuy = "Hủy thủ công từ QL HSD"
                    };

                    HangHuyDAO.ThemHangHuy(hangHuy);
                    MessageBox.Show("Chuyển hàng hủy thành công!", "Thành công");

                    // Tải lại toàn bộ dữ liệu để cập nhật giao diện
                    LoadAllData();
                    UpdateMasterAndDetailGrids();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi chuyển hàng hủy: " + ex.Message, "Lỗi");
                }
            }
        }

        #endregion

        #region === Core Logic & UI Update ===

        // 6. Hàm cập nhật cả hai lưới dựa trên bộ lọc (Đã sửa lỗi)
        private void UpdateMasterAndDetailGrids()
        {
            if (danhSachTonKho == null) return;

            isUpdatingGrids = true; // Bật cờ, báo hiệu đang cập nhật tự động

            string filter = cbo_Loc.SelectedItem?.ToString() ?? "Tất cả";
            List<LoHangTonKho> filteredLots;

            switch (filter)
            {
                case "Đã hết hạn":
                case "Sắp hết hạn (dưới 1 tháng)":
                    filteredLots = danhSachTonKho.Where(x => x.TrangThai == filter).ToList();
                    break;
                case "Sắp hết hạn (dưới 3 tháng)":
                    filteredLots = danhSachTonKho.Where(x => x.TrangThai.StartsWith("Sắp hết hạn")).ToList();
                    break;
                default:
                    filteredLots = danhSachTonKho;
                    break;
            }

            var productIdsInFilter = filteredLots.Select(lot => lot.MaSP).Distinct();

            var allProducts = HanSuDungDAO.GetSanPhamListWithTotalStock();
            var masterList = allProducts
                .Where(sp => filter == "Tất cả" || productIdsInFilter.Contains(sp.MaSP))
                .ToList();

            dgvSanPham.DataSource = masterList;

            isUpdatingGrids = false; // Tắt cờ

            if (dgvSanPham.Rows.Count > 0)
            {
                dgvSanPham.CurrentCell = dgvSanPham.Rows[0].Cells[0];
            }

            // Kích hoạt thủ công để hiển thị chi tiết
            dgvSanPham_SelectionChanged(null, null);
        }

        // 7. Hàm lọc và hiển thị dữ liệu chi tiết
        private void FilterAndDisplayDetailData()
        {
            if (dgvSanPham.CurrentRow == null)
            {
                HienThiDanhSachChiTiet(new List<LoHangTonKho>());
                return;
            }

            string selectedMaSP = dgvSanPham.CurrentRow.Cells["MaSP"].Value.ToString();
            var listTheoSanPham = danhSachTonKho.Where(lot => lot.MaSP == selectedMaSP).ToList();
            HienThiDanhSachChiTiet(listTheoSanPham);
        }

        // 8. Hàm hiển thị danh sách chi tiết lên lưới bên phải
        private void HienThiDanhSachChiTiet(List<LoHangTonKho> list)
        {
            lblNoResults.Visible = !list.Any();
            dgv_HSD.Visible = list.Any();
            dgv_HSD.DataSource = list.Any() ? list : null;

            if (list.Any() && dgv_HSD.Columns.Count > 0)
            {
                dgv_HSD.Columns["MaSP"].Visible = false;
                dgv_HSD.Columns["TenSP"].Visible = false;
                dgv_HSD.Columns["MaCTNK"].HeaderText = "Mã Lô";
                dgv_HSD.Columns["MaNCC"].HeaderText = "Mã NCC";
                dgv_HSD.Columns["DonGiaNhap"].HeaderText = "Đơn Giá Nhập";
                dgv_HSD.Columns["SoLuongTon"].HeaderText = "Tồn Kho";
                dgv_HSD.Columns["NSX"].HeaderText = "Ngày Sản Xuất";
                dgv_HSD.Columns["HSD"].HeaderText = "Hạn Sử Dụng";
                dgv_HSD.Columns["TrangThai"].HeaderText = "Trạng Thái";

                dgv_HSD.Columns["NSX"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgv_HSD.Columns["HSD"].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        // 9. Hàm cập nhật panel thông tin
        private void UpdateInfoPanel()
        {
            if (dgvSanPham.CurrentRow != null)
            {
                lbl_Info_TenSP.Text = "Tên sản phẩm: " + dgvSanPham.CurrentRow.Cells["TenSP"].Value.ToString();
                lbl_Info_MaSP.Text = "Mã SP: " + dgvSanPham.CurrentRow.Cells["MaSP"].Value.ToString();
                lbl_Info_TongTon.Text = "Tổng tồn: " + dgvSanPham.CurrentRow.Cells["TongTonKho"].Value.ToString();
            }
            else
            {
                lbl_Info_TenSP.Text = "Tên sản phẩm: ";
                lbl_Info_MaSP.Text = "Mã SP: ";
                lbl_Info_TongTon.Text = "Tổng tồn: ";
            }
        }

        #endregion

        #region === Helper Methods & Formatting ===

        // 10. Hàm tính trạng thái HSD
        private string TinhTrangHSD(DateTime hsd)
        {
            DateTime today = DateTime.Today;
            if (hsd < today) return "Đã hết hạn";
            if (hsd < today.AddMonths(1)) return "Sắp hết hạn (dưới 1 tháng)";
            if (hsd < today.AddMonths(3)) return "Sắp hết hạn (dưới 3 tháng)";
            return "Còn hạn";
        }

        // 11. Hàm tô màu cho lưới TỔNG QUAN
        private void dgvSanPham_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvSanPham.Rows[e.RowIndex];
            string trangThai = row.Cells["TrangThaiTongHop"].Value?.ToString();

            // Tạo một font chữ in đậm
            Font boldFont = new Font(e.CellStyle.Font, FontStyle.Bold);

            if (trangThai == "Đã hết hạn")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40); // Nền đen
                row.DefaultCellStyle.ForeColor = Color.White; // Chữ trắng
                row.DefaultCellStyle.Font = boldFont;
            }
            else if (trangThai == "Sắp hết hạn (dưới 1 tháng)")
            {
                row.DefaultCellStyle.BackColor = Color.Firebrick; // Màu đỏ gạch
                row.DefaultCellStyle.ForeColor = Color.White; // Chữ trắng
                row.DefaultCellStyle.Font = boldFont;
            }
            else if (trangThai == "Sắp hết hạn (dưới 3 tháng)")
            {
                row.DefaultCellStyle.BackColor = Color.Gold; // Màu vàng gold
                row.DefaultCellStyle.ForeColor = Color.Black;
                row.DefaultCellStyle.Font = e.CellStyle.Font; // Giữ nguyên font thường
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;
                row.DefaultCellStyle.Font = e.CellStyle.Font; // Giữ nguyên font thường
            }
        }

        // 12. Hàm tô màu cho lưới CHI TIẾT
        private void dgv_HSD_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv_HSD.Rows[e.RowIndex];
            string trangThai = row.Cells["TrangThai"].Value?.ToString();

            // Tạo một font chữ in đậm
            Font boldFont = new Font(e.CellStyle.Font, FontStyle.Bold);

            if (trangThai == "Đã hết hạn")
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40); // Nền đen
                row.DefaultCellStyle.ForeColor = Color.White; // Chữ trắng
                row.DefaultCellStyle.Font = boldFont;
            }
            else if (trangThai == "Sắp hết hạn (dưới 1 tháng)")
            {
                row.DefaultCellStyle.BackColor = Color.Firebrick; // Màu đỏ gạch
                row.DefaultCellStyle.ForeColor = Color.White; // Chữ trắng
                row.DefaultCellStyle.Font = boldFont;
            }
            else if (trangThai == "Sắp hết hạn (dưới 3 tháng)")
            {
                row.DefaultCellStyle.BackColor = Color.Gold; // Màu vàng gold
                row.DefaultCellStyle.ForeColor = Color.Black;
                row.DefaultCellStyle.Font = e.CellStyle.Font; // Giữ nguyên font thường
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;
                row.DefaultCellStyle.Font = e.CellStyle.Font; // Giữ nguyên font thường
            }
        }

        #endregion
    }
}