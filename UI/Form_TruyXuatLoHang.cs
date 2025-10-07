using System;
using System.Linq;
using System.Windows.Forms;
using BTL_Nhom7_CNPM.DAO;
using BTL_Nhom7_CNPM.Model;

namespace BTL_Nhom7_CNPM.UI
{
    public partial class Form_TruyXuatLoHang : Form
    {
        public Form_TruyXuatLoHang()
        {
            InitializeComponent();
            ClearForm(); // Xóa trắng form khi khởi động
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string maLo = txtMaLo.Text.Trim();
            if (string.IsNullOrEmpty(maLo))
            {
                MessageBox.Show("Vui lòng nhập Mã Lô cần tra cứu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                BaoCaoTruyXuatLo baoCao = TruyXuatDAO.GetBaoCao(maLo);

                if (baoCao == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin cho Mã Lô này.", "Không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                }
                else
                {
                    DisplayBaoCao(baoCao);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi truy xuất dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayBaoCao(BaoCaoTruyXuatLo baoCao)
        {
            // 1. Hiển thị thông tin chung
            lblMaSP.Text = "Mã SP: " + baoCao.ThongTinLo.MaSP;
            lblTenSP.Text = "Tên sản phẩm: " + baoCao.TenSP;
            lblNCC.Text = "Nhà cung cấp: " + baoCao.TenNCC;
            lblSLNhap.Text = "Số lượng nhập: " + baoCao.ThongTinLo.SLNhap;
            lblNSX.Text = "Ngày sản xuất: " + baoCao.ThongTinLo.NSX.ToString("dd/MM/yyyy");
            lblHSD.Text = "Hạn sử dụng: " + baoCao.ThongTinLo.HSD.ToString("dd/MM/yyyy");

            // 2. Hiển thị lịch sử bán hàng
            dgvLichSuBan.DataSource = baoCao.LichSuBanHang;
            if (dgvLichSuBan.Columns.Count > 0)
            {
                dgvLichSuBan.Columns["NgayBan"].HeaderText = "Ngày Bán";
                dgvLichSuBan.Columns["SLBan"].HeaderText = "Số Lượng";
                dgvLichSuBan.Columns["MaHD"].HeaderText = "Mã Hóa Đơn";
                dgvLichSuBan.Columns["NgayBan"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvLichSuBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            // 3. Hiển thị lịch sử hủy hàng
            dgvLichSuHuy.DataSource = baoCao.LichSuHuyHang;
            if (dgvLichSuHuy.Columns.Count > 0)
            {
                dgvLichSuHuy.Columns["NgayHuy"].HeaderText = "Ngày Hủy";
                dgvLichSuHuy.Columns["SLHuy"].HeaderText = "Số Lượng";
                dgvLichSuHuy.Columns["LyDoHuy"].HeaderText = "Lý Do";
                dgvLichSuHuy.Columns["NgayHuy"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvLichSuHuy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvLichSuHuy.Columns["MaHangHuy"].Visible = false;
                dgvLichSuHuy.Columns["MaSP"].Visible = false;
                dgvLichSuHuy.Columns["MaCTNK"].Visible = false;
            }

            // 4. Hiển thị tóm tắt tồn kho
            int tongBan = baoCao.LichSuBanHang.Sum(x => x.SLBan);
            int tongHuy = baoCao.LichSuHuyHang.Sum(x => x.SLHuy);

            lblSLNhap_Sum.Text = "Số lượng nhập ban đầu: " + baoCao.ThongTinLo.SLNhap;
            lblTongBan.Text = "Tổng số lượng đã bán: " + tongBan;
            lblTongHuy.Text = "Tổng số lượng đã hủy: " + tongHuy;
            lblTonKho.Text = "Tồn kho hiện tại: " + baoCao.TonKhoHienTai;
        }

        private void ClearForm()
        {
            lblMaSP.Text = "Mã SP: ";
            lblTenSP.Text = "Tên sản phẩm: ";
            lblNCC.Text = "Nhà cung cấp: ";
            lblSLNhap.Text = "Số lượng nhập: ";
            lblNSX.Text = "Ngày sản xuất: ";
            lblHSD.Text = "Hạn sử dụng: ";

            dgvLichSuBan.DataSource = null;
            dgvLichSuHuy.DataSource = null;

            lblSLNhap_Sum.Text = "Số lượng nhập ban đầu: ";
            lblTongBan.Text = "Tổng số lượng đã bán: ";
            lblTongHuy.Text = "Tổng số lượng đã hủy: ";
            lblTonKho.Text = "Tồn kho hiện tại: ";
        }
    }
}