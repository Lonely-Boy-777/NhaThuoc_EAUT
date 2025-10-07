using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using BTL_Nhom7_CNPM.DAO;
using BTL_Nhom7_CNPM.Model;

namespace BTL_Nhom7_CNPM.UI
{
    public partial class Form_NhapDonThuoc : Form
    {
        public DonThuoc ThongTinDonThuoc { get; private set; }
        public KhachHang ThongTinKhachHang { get; private set; }

        public Form_NhapDonThuoc()
        {
            InitializeComponent();
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                ofd.Title = "Chọn ảnh đơn thuốc";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtDuongDanAnh.Text = ofd.FileName;
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra hiệu lực đơn thuốc (5 ngày)
            DateTime ngayKeDon = dtpNgayKeDon.Value;
            if (ngayKeDon.Date > DateTime.Today || (DateTime.Today - ngayKeDon.Date).TotalDays > 5)
            {
                MessageBox.Show("Đơn thuốc không hợp lệ. Đơn thuốc chỉ có hiệu lực trong vòng 5 ngày và không được kê sau ngày hiện tại.", "Lỗi Hiệu lực Đơn thuốc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Kiểm tra các trường bắt buộc
            if (string.IsNullOrWhiteSpace(txtHoTenBenhNhan.Text) || string.IsNullOrWhiteSpace(txtSdtKH.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ tên Bệnh nhân và Số điện thoại.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Kiểm tra định dạng SĐT
            string sdt = txtSdtKH.Text.Trim();
            if (!Regex.IsMatch(sdt, @"^(0[3|5|7|8|9])([0-9]{8})$"))
            {
                MessageBox.Show("Số điện thoại không hợp lệ! SĐT phải có 10 số và bắt đầu bằng 03, 05, 07, 08, 09.", "Lỗi định dạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // 4. KIỂM TRA, TẠO MỚI HOẶC CẬP NHẬT KHÁCH HÀNG
                KhachHang kh = KhachHangDAO.GetKhachHangBySdt(sdt); 
                if (kh == null)
                {
                    // Nếu khách hàng chưa tồn tại, tạo mới
                    kh = new KhachHang
                    {
                        MaKH = KhachHangDAO.GenerateMaKH(), 
                        HoTenKH = txtHoTenBenhNhan.Text.Trim(),
                        SoDienThoaiKH = sdt,
                        DiaChi = txtDiaChi.Text.Trim()
                    };
                    KhachHangDAO.AddKhachHang(kh); 
                }
                else
                {
                    // (Tùy chọn) Nếu khách hàng đã tồn tại, có thể cập nhật lại thông tin nếu có thay đổi
                    kh.HoTenKH = txtHoTenBenhNhan.Text.Trim();
                    kh.DiaChi = txtDiaChi.Text.Trim();
                    KhachHangDAO.UpdateKhachHang(kh);
                }

                // Gán thông tin khách hàng để Form Bán Hàng có thể sử dụng
                this.ThongTinKhachHang = kh;

                // 5. Tạo và lưu Đơn thuốc
                this.ThongTinDonThuoc = new DonThuoc
                {
                    MaDonThuoc = DonThuocDAO.GenerateMaDonThuoc(),
                    MaKH = kh.MaKH,
                    HoTenBenhNhan = txtHoTenBenhNhan.Text.Trim(),
                    ChanDoan = txtChanDoan.Text.Trim(),
                    HoTenBacSi = txtHoTenBacSi.Text.Trim(),
                    NoiKhamBenh = txtNoiKham.Text.Trim(),
                    NgayKeDon = ngayKeDon,
                    DuongDanAnhDonThuoc = txtDuongDanAnh.Text.Trim()
                };
                DonThuocDAO.AddDonThuoc(this.ThongTinDonThuoc); // [cite: 1647]

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi khi lưu thông tin: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void Form_NhapDonThuoc_Load(object sender, EventArgs e)
        {

        }

      
private void txtSdtKH_Leave(object sender, EventArgs e)
        {
            string sdt = txtSdtKH.Text.Trim();

            // Chỉ tìm kiếm nếu SĐT có đủ 10 số
            if (sdt.Length == 10)
            {
                KhachHang kh = KhachHangDAO.GetKhachHangBySdt(sdt);
                if (kh != null)
                {
                    // Nếu tìm thấy khách hàng, tự động điền thông tin
                    MessageBox.Show("Đã tìm thấy thông tin khách hàng.", "Thông báo");
                    txtHoTenBenhNhan.Text = kh.HoTenKH;
                    txtDiaChi.Text = kh.DiaChi;
                    // Bạn có thể điền thêm các thông tin khác nếu có
                }
            }
        }

        private void chkDuocSiKeDon_CheckedChanged(object sender, EventArgs e)
        {
            // Trong file Form_NhapDonThuoc.cs

            if (chkDuocSiKeDon.Checked)
            {
                // Nếu được check, tự động điền thông tin nhân viên đang đăng nhập
                txtHoTenBacSi.Text = UserSession.HoTen; // Lấy từ session
                txtNoiKham.Text = "Nhà thuốc EAUT";    // Tên nhà thuốc của bạn

                // (Tùy chọn) Khóa 2 ô này lại để tránh sửa đổi
                txtHoTenBacSi.ReadOnly = true;
                txtNoiKham.ReadOnly = true;
            }
            else
            {
                // Nếu bỏ check, xóa trắng và cho phép nhập lại
                txtHoTenBacSi.Clear();
                txtNoiKham.Clear();
                txtHoTenBacSi.ReadOnly = false;
                txtNoiKham.ReadOnly = false;
            }
        }
    }
    
}