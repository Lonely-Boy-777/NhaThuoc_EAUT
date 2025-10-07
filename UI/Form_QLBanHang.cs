using System;
using System.IO;

using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using Microsoft.VisualBasic;
using System.Text;
using System.Threading.Tasks;
using BTL_Nhom7_CNPM.DAO;
using BTL_Nhom7_CNPM.Model;
using BTL_Nhom7_CNPM.UI;
using Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;  // Dùng cho giải phóng tài nguyên Excel

namespace BTL_Nhom7_CNPM
{
    public partial class Form_QLBanHang : Form
    {
        private string maHD = string.Empty; // Mã hóa đơn cần in
        private HoaDon hoaDon; // Đối tượng chứa thông tin hóa đơn
        private List<ChiTietHoaDon> chiTietHoaDonList; // Danh sách chi tiết hóa đơn
        private List<SanPham> sanPhamList; // Danh sách sản phẩm để tìm kiếm
        private Dictionary<string, DonThuoc> cacDonThuocDaNhap = new Dictionary<string, DonThuoc>();
        public Form_QLBanHang()
        {
            InitializeComponent();
            chiTietHoaDonList = new List<ChiTietHoaDon>(); // Khởi tạo danh sách chi tiết hóa đơn
            dtp_NgayBan.Format = DateTimePickerFormat.Custom;
            dtp_NgayBan.CustomFormat = "dd/MM/yyyy";
        }

        // Load bảng sản phẩm vào DataGridView
        private void Form_QLBanHang_Load(object sender, EventArgs e)
        {
           
        
            LoadSanPham();
            //CapNhatChiTietHoaDonGrid();
            dgv_sanpham.AllowUserToResizeColumns = false;

            dgv_cthoadon.AllowUserToResizeRows = false;
            dgv_sanpham.AllowUserToResizeRows = false;
        }

        // Hàm load sản phẩm vào DataGridView
        private void LoadSanPham()
        {
            sanPhamList = BanHangDAO.LayDanhSachSanPham();
            dgv_sanpham.DataSource = sanPhamList;

            // Hiển thị tên cột tiếng Việt
            dgv_sanpham.Columns["MaSP"].HeaderText = "Mã sản phẩm";
            dgv_sanpham.Columns["TenSP"].HeaderText = "Tên sản phẩm";
            dgv_sanpham.Columns["GiaBan"].HeaderText = "Giá bán";
            dgv_sanpham.Columns["SoLuongTonKho"].HeaderText = "Số lượng tồn kho";

            dgv_sanpham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Tùy chỉnh kiểu dữ liệu
            dgv_sanpham.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
            dgv_sanpham.Columns["GiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            txt_TongHD.Enabled = false;
            txt_MaHD.Enabled = false;
            txt_NguoiBan.Enabled = false;
            btn_huy.Enabled = false;
            btn_luu.Enabled = false;
            dtp_NgayBan.Enabled = false;
        }

        // Tạo mã hóa đơn tự động và lấy tên nhân viên
        private void btn_taohd_Click(object sender, EventArgs e)
        {
            // Tạo mã hóa đơn tự động
            maHD = "HD" + DateTime.Now.ToString("yyyyMMddHHmmss");

            // Lấy tên nhân viên từ session
            string tenNhanVien = UserSession.HoTen;
            txt_MaHD.Text = maHD;
            txt_NguoiBan.Text = tenNhanVien;

            // Lấy ngày giờ hệ thống
            dtp_NgayBan.Value = DateTime.Now;
            btn_luu.Enabled = true;
            btn_huy.Enabled = true;
            btn_taohd.Enabled = false;
        }

        // Thêm sản phẩm vào chi tiết hóa đơn từ DataGridView sản phẩm
        private void dgv_sanpham_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (string.IsNullOrEmpty(maHD))
            {
                MessageBox.Show("Vui lòng tạo hóa đơn trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (e.RowIndex < 0 || e.Button != MouseButtons.Right) return;

            var sanPhamDuocChon = dgv_sanpham.Rows[e.RowIndex].DataBoundItem as SanPham;
            if (sanPhamDuocChon == null) return;

            bool isKeDon = (sanPhamDuocChon.PhanLoai == "Kê đơn (Rx)");
            string maDonThuocChoSanPham = null; // Mã đơn thuốc sẽ được gán cho sản phẩm này

            if (isKeDon)
            {
                // Nếu đã có ít nhất 1 đơn thuốc được nhập cho hóa đơn này
                if (cacDonThuocDaNhap.Any())
                {
                    var luaChon = MessageBox.Show(
                        "Sản phẩm này thuộc về đơn thuốc đã nhập trước đó?\n\n- Nhấn 'Yes' để dùng lại đơn đã có.\n- Nhấn 'No' để nhập một đơn thuốc mới.",
                        "Chọn Đơn Thuốc",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (luaChon == DialogResult.Yes)
                    {
                        // Mở form phụ để người dùng chọn từ các đơn đã nhập
                        using (Form_ChonDonThuoc formChon = new Form_ChonDonThuoc(cacDonThuocDaNhap))
                        {
                            if (formChon.ShowDialog() == DialogResult.OK)
                            {
                                maDonThuocChoSanPham = formChon.MaDonThuocDaChon;
                            }
                            else return; // Người dùng hủy chọn
                        }
                    }
                    else // Người dùng chọn 'No', muốn nhập đơn mới
                    {
                        maDonThuocChoSanPham = NhapDonThuocMoi();
                        if (maDonThuocChoSanPham == null) return; // Người dùng hủy nhập
                    }
                }
                else // Đây là thuốc kê đơn ĐẦU TIÊN được thêm vào
                {
                    maDonThuocChoSanPham = NhapDonThuocMoi();
                    if (maDonThuocChoSanPham == null) return; // Người dùng hủy nhập
                }
            }

            // Mở form chọn lô và thêm vào giỏ hàng với mã đơn thuốc tương ứng
            ThemSanPhamVaoGioHang(sanPhamDuocChon, maDonThuocChoSanPham);
        }

        // Hàm phụ để gọi Form_NhapDonThuoc và trả về mã đơn
        private string NhapDonThuocMoi()
        {
            using (Form_NhapDonThuoc formDonThuoc = new Form_NhapDonThuoc())
            {
                if (formDonThuoc.ShowDialog() == DialogResult.OK)
                {
                    DonThuoc donThuocMoi = formDonThuoc.ThongTinDonThuoc;
                    // Thêm đơn thuốc mới vào Dictionary để quản lý
                    if (!cacDonThuocDaNhap.ContainsKey(donThuocMoi.MaDonThuoc))
                    {
                        cacDonThuocDaNhap.Add(donThuocMoi.MaDonThuoc, donThuocMoi);
                    }
                    return donThuocMoi.MaDonThuoc;
                }
            }
            return null; // Trả về null nếu người dùng hủy
        }

        // Sửa lại hàm này để nhận nguyên đối tượng SanPham
        private void ThemSanPhamVaoGioHang(SanPham sanPham, string maDonThuoc)
        {
            using (Form_ChonLoSanPham formChonLo = new Form_ChonLoSanPham(sanPham.MaSP, sanPham.TenSP))
            {
                if (formChonLo.ShowDialog() == DialogResult.OK)
                {
                    // ... (Logic thêm/cập nhật giỏ hàng của bạn)
                    AddOrUpdateChiTiet(formChonLo.MaCTNKDaChon, sanPham.MaSP, sanPham.TenSP, formChonLo.SoLuongBan, sanPham.GiaBan, maDonThuoc);
                    CapNhatChiTietHoaDonGrid();
                }
            }
        }
        // Tách helper để thêm/cập nhật dòng trong giỏ hàng
        private void AddOrUpdateChiTiet(string maCTNK, string maSP, string tenSP, int soLuong, decimal giaBan, string maDonThuoc)
        {
            // Tìm sản phẩm trong giỏ hàng có cùng Mã Lô (MaCTNK)
            var existingItem = chiTietHoaDonList.FirstOrDefault(ct => ct.MaCTNK == maCTNK);

            if (existingItem != null)
            {
                // Nếu đã tồn tại, cộng dồn số lượng và cập nhật thành tiền
                existingItem.SLBan += soLuong;
                existingItem.ThanhTien = existingItem.SLBan * giaBan;
            }
            else
            {
                // Nếu chưa tồn tại, thêm một dòng mới vào giỏ hàng
                chiTietHoaDonList.Add(new ChiTietHoaDon
                {
                    MaCTHD = "CTHD" + DateTime.Now.ToString("yyyyMMddHHmmssfff"), // Mã CTHD duy nhất
                    MaHD = maHD,
                    MaSP = maSP,
                    TenSP = tenSP, // Gán tên sản phẩm vào đây để hiển thị
                    MaCTNK = maCTNK,
                    SLBan = soLuong,
                    ThanhTien = soLuong * giaBan,
                    MaDonThuoc = maDonThuoc // Gán mã đơn thuốc (có thể là null)
                });
            }
        }
        private void CapNhatChiTietHoaDonGrid()
        {
            // 1. Reset DataSource để đảm bảo DataGridView được làm mới hoàn toàn
            dgv_cthoadon.DataSource = null;

            // 2. Gán trực tiếp danh sách giỏ hàng vào DataSource.
            if (chiTietHoaDonList != null && chiTietHoaDonList.Any())
            {
                dgv_cthoadon.DataSource = chiTietHoaDonList.ToList();
            }

            // 3. Cài đặt lại tiêu đề và định dạng cho các cột (chỉ thực hiện nếu có dữ liệu)
            if (dgv_cthoadon.Columns.Count > 0)
            {
                // Đặt tiêu đề (HeaderText) cho các cột
                dgv_cthoadon.Columns["MaSP"].HeaderText = "Mã SP";
                dgv_cthoadon.Columns["TenSP"].HeaderText = "Tên Sản Phẩm";
                dgv_cthoadon.Columns["MaCTNK"].HeaderText = "Mã Lô";
                dgv_cthoadon.Columns["SLBan"].HeaderText = "SL Bán";
                dgv_cthoadon.Columns["ThanhTien"].HeaderText = "Thành Tiền";
                dgv_cthoadon.Columns["MaDonThuoc"].HeaderText = "Mã Đơn Thuốc";

                // Định dạng cột tiền tệ để dễ đọc hơn (ví dụ: 100,000)
                dgv_cthoadon.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                dgv_cthoadon.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                // Ẩn các cột không cần thiết cho người dùng
                dgv_cthoadon.Columns["MaCTHD"].Visible = false;
                dgv_cthoadon.Columns["MaHD"].Visible = false;

                // Điều chỉnh độ rộng cột cho phù hợp
                dgv_cthoadon.Columns["TenSP"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            // 4. Tính toán và cập nhật lại tổng tiền trên hóa đơn
            decimal tongHD = chiTietHoaDonList.Sum(ct => ct.ThanhTien);
            txt_TongHD.Text = tongHD.ToString("N0"); // Định dạng số cho dễ đọc
        }

        // Hàm lưu hóa đơn và chi tiết hóa đơn vào cơ sở dữ liệu
        private async void btn_luu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra các điều kiện cơ bản (giữ nguyên như cũ)
            if (string.IsNullOrEmpty(maHD))
            {
                MessageBox.Show("Chưa tạo hóa đơn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (chiTietHoaDonList.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm trong hóa đơn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Validate hạn sử dụng (giữ nguyên như cũ)
            foreach (var ct in chiTietHoaDonList)
            {
                var lo = NhapKhoDAO.GetLoByMaCTNK(ct.MaCTNK);
                if (lo != null && lo.HSD < DateTime.Today)
                {
                    MessageBox.Show($"Sản phẩm '{ct.TenSP}' thuộc lô {ct.MaCTNK} đã hết hạn. Vui lòng xóa khỏi hóa đơn.", "Lỗi Hạn Sử Dụng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // 2. Chuẩn bị dữ liệu hóa đơn (KHÔNG LƯU VỘI)
            HoaDon hd = new HoaDon
            {
                MaHD = maHD,
                MaTK = UserSession.MaTK,
                NgayBan = DateTime.Now,
                TongHD = chiTietHoaDonList.Sum(ct => ct.ThanhTien),
                MaKH = cboKhachHang.SelectedValue?.ToString(),
                PhuongThucThanhToan = cboPhuongThuc.SelectedItem?.ToString()
            };

            // 3. XỬ LÝ THEO PHƯƠNG THỨC THANH TOÁN
            if (hd.PhuongThucThanhToan == "Chuyển khoản")
            {
                // ---- LUỒNG THANH TOÁN QR ----
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    // Tạo mã QR ngay lập tức
                    byte[] qrImageBytes = await VietQRApiClient.GenerateQrCodeAsync((long)hd.TongHD, hd.MaHD);

                    using (Form_HienThiQR formQR = new Form_HienThiQR())
                    {
                        formQR.SetQrImage(qrImageBytes);
                        this.Cursor = Cursors.Default; // Trả lại con trỏ bình thường khi form QR hiện lên

                        // Hiển thị form QR và chờ nhân viên xác nhận
                        if (formQR.ShowDialog() == DialogResult.OK)
                        {
                            // Nếu nhân viên xác nhận đã thanh toán, BẮT ĐẦU LƯU GIAO DỊCH
                            HoanTatGiaoDich(hd);
                        }
                        else
                        {
                            // Nếu nhân viên nhấn Hủy, không làm gì cả.
                            // Giao dịch không được lưu, form bán hàng giữ nguyên trạng thái.
                            MessageBox.Show("Giao dịch chuyển khoản đã được hủy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception qrEx)
                {
                    MessageBox.Show("Lỗi khi tạo mã QR: " + qrEx.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    this.Cursor = Cursors.Default; // Đảm bảo con trỏ luôn trở lại bình thường
                }
            }
            else
            {
                // ---- LUỒNG THANH TOÁN TIỀN MẶT hoặc phương thức khác ----
                // Với tiền mặt, ta hoàn tất giao dịch ngay lập tức
                HoanTatGiaoDich(hd);
            }
        }
        private void btn_huy_Click(object sender, EventArgs e)
        {
            var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn hủy hóa đơn này?",
                                           "Xác nhận hủy",
                                           MessageBoxButtons.YesNo,
                                           MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                ResetForm();
            }
        }
        private void HoanTatGiaoDich(HoaDon hd)
        {
            try
            {
                // 1. Bắt đầu lưu vào CSDL
                BanHangDAO.LuuHoaDon(hd);

                foreach (var ct in chiTietHoaDonList)
                {
                    BanHangDAO.LuuChiTietHoaDon(ct);
                    BanHangDAO.CapNhatSoLuongTonKhoTheoLo(ct.MaCTNK, ct.SLBan);
                }

                MessageBox.Show("Lưu hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 2. Hỏi in hóa đơn
                var confirmPrint = MessageBox.Show("Bạn có muốn in hóa đơn ra file Excel không?", "Xác nhận in", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmPrint == DialogResult.Yes)
                {
                    InHoaDonRaExcel();
                }

                // 3. Dọn dẹp và chuẩn bị cho hóa đơn tiếp theo
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình hoàn tất giao dịch: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ResetForm()
        {
            // Xóa các trường nhập liệu
            txt_MaHD.Clear();
            txt_NguoiBan.Clear();
            txt_TongHD.Clear();
            // Nên reset cả các combobox nếu có
            // cboKhachHang.SelectedIndex = -1;
            // cboPhuongThuc.SelectedIndex = -1;

            // Làm trống giỏ hàng và DataGridView
            chiTietHoaDonList.Clear();
            dgv_cthoadon.DataSource = null;

            // Xóa bộ nhớ đệm đơn thuốc
            cacDonThuocDaNhap.Clear();

            // Reset mã hóa đơn
            maHD = string.Empty;

            // Cập nhật trạng thái các nút điều khiển
            btn_taohd.Enabled = true; // Kích hoạt lại nút tạo hóa đơn
            btn_huy.Enabled = false;
            btn_luu.Enabled = false;

            // Vô hiệu hóa các trường không cho phép nhập trực tiếp
            txt_MaHD.Enabled = false;
            txt_NguoiBan.Enabled = false;
            txt_TongHD.Enabled = false;
            dtp_NgayBan.Enabled = false;


            LoadSanPham();
        }
        // In hóa đơn ra file Excel
        private void InHoaDonRaExcel()
        {
            try
            {
                // Lấy tên người bán từ session
                string tenNguoiBan = UserSession.HoTen;

                // Đường dẫn lưu tệp cố định
                string folderPath = @"D:\code\hoadon";

                // Tạo thư mục nếu chưa tồn tại
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Tên file với đường dẫn cố định
                string fileName = Path.Combine(folderPath, $"HoaDon_{maHD}.xlsx");

                // Tạo ứng dụng Excel mới
                var excelApp = new Microsoft.Office.Interop.Excel.Application();
                excelApp.Visible = false;

                // Tạo workbook và worksheet
                Workbook workbook = excelApp.Workbooks.Add();
                Worksheet worksheet = (Worksheet)workbook.Worksheets[1];

                // Thêm thông tin cơ bản của hóa đơn
                worksheet.Cells[1, 1] = "Siêu thị mini 7SELL";
                worksheet.Cells[2, 1] = $"Mã hóa đơn: {maHD}";
                worksheet.Cells[3, 1] = $"Người bán: {tenNguoiBan}";
                worksheet.Cells[4, 1] = $"Ngày in hóa đơn: {DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")}";
                worksheet.Cells[6, 1] = "Chi tiết hóa đơn:";

                // Đặt tiêu đề cho các cột
                worksheet.Cells[7, 1] = "Mã sản phẩm";
                worksheet.Cells[7, 2] = "Tên sản phẩm";
                worksheet.Cells[7, 3] = "Số lượng";
                worksheet.Cells[7, 4] = "Đơn giá";
                worksheet.Cells[7, 5] = "Thành tiền";

                // Đổ dữ liệu từ HoaDon và ChiTietHoaDon vào Excel
                int row = 8;
                decimal tongHoaDon = 0;
                foreach (var chiTiet in chiTietHoaDonList)
                {
                    var sanPham = BanHangDAO.LayThongTinSanPham(chiTiet.MaSP);
                    worksheet.Cells[row, 1] = chiTiet.MaSP;
                    worksheet.Cells[row, 2] = sanPham.TenSP;
                    worksheet.Cells[row, 3] = chiTiet.SLBan;
                    worksheet.Cells[row, 4] = sanPham.GiaBan;
                    worksheet.Cells[row, 5] = chiTiet.ThanhTien;
                    tongHoaDon += chiTiet.ThanhTien;
                    row++;
                }

                // Thêm tổng hóa đơn
                worksheet.Cells[row, 4] = "Tổng hóa đơn:";
                worksheet.Cells[row, 5] = tongHoaDon;
                string tongBangChu = ConvertNumberToText(tongHoaDon);
                worksheet.Cells[row + 1, 4] = "Bằng chữ:";
                worksheet.Cells[row + 1, 5] = tongBangChu;

                // Lưu file Excel vào vị trí đã chọn
                workbook.SaveAs(fileName);
                workbook.Close();
                excelApp.Quit();

                // Giải phóng tài nguyên
                Marshal.ReleaseComObject(worksheet);
                Marshal.ReleaseComObject(workbook);
                Marshal.ReleaseComObject(excelApp);
                GC.Collect();

                MessageBox.Show($"Hóa đơn đã được in ra file Excel: {fileName}", "In hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi in hóa đơn ra Excel: {ex.Message}");
            }
        }


        private void btn_xoasp_Click(object sender, EventArgs e)
        {
            if (dgv_cthoadon.CurrentRow != null)
            {
               // string tenSP = dgv_cthoadon.Rows[e.RowIndex].Cells["MaSP"].Value.ToString();
                // Hiển thị hộp thoại xác nhận xóa
                var confirmResult = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này khỏi hóa đơn?",
                                                    "Xác nhận xóa",
                                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    int rowIndex = dgv_cthoadon.CurrentCell.RowIndex;
                    chiTietHoaDonList.RemoveAt(rowIndex);

                    // Cập nhật lại DataGridView chi tiết hóa đơn
                    dgv_cthoadon.DataSource = null;
                    dgv_cthoadon.DataSource = chiTietHoaDonList;

                    // Thiết lập lại tiêu đề cột
                    dgv_cthoadon.Columns["MaCTHD"].HeaderText = "Mã CTHD";
                    dgv_cthoadon.Columns["MaSP"].HeaderText = "Mã sản phẩm";
                    dgv_cthoadon.Columns["SLBan"].HeaderText = "Số lượng bán";
                    dgv_cthoadon.Columns["ThanhTien"].HeaderText = "Thành tiền";
                    dgv_cthoadon.Columns["MaHD"].HeaderText = "Mã hóa đơn";

                    // Cập nhật tổng tiền hóa đơn
                    decimal tongHD = chiTietHoaDonList.Sum(ct => ct.ThanhTien);
                    txt_TongHD.Text = tongHD.ToString();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để xóa.");
            }
        }



        private void txt_timkiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txt_timkiem.Text.Trim().ToLower();

            var filteredList = BanHangDAO.LayDanhSachSanPham()
                .Where(sp => sp.TenSP.ToLower().Contains(keyword))
                .ToList();

            dgv_sanpham.DataSource = filteredList;
        }
        private string ConvertNumberToText(decimal number)
        {
            if (number == 0) return "Không đồng";

            string[] units = { "", "mươi", "trăm", "nghìn", "triệu", "tỷ" };
            string[] digits = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };

            string result = "";
            string numberString = number.ToString("F0"); // Chuyển số thành chuỗi không phần thập phân
            int length = numberString.Length;

            bool isPreviousZero = false; // Theo dõi chữ số trước đó có phải 0 không

            for (int i = 0; i < length; i++)
            {
                int currentDigit = int.Parse(numberString[i].ToString());
                int position = length - i - 1; // Vị trí từ hàng đơn vị trở lên

                if (currentDigit == 0)
                {
                    isPreviousZero = true;
                    if (position % 3 == 0 && i > 0) // Xử lý "nghìn", "triệu", "tỷ"
                    {
                        if (!result.EndsWith("nghìn ") && !result.EndsWith("triệu ") && !result.EndsWith("tỷ "))
                        {
                            result += units[position / 3 + 2] + " ";
                        }
                    }
                    continue;
                }

                if (position % 3 == 1) // Hàng chục
                {
                    if (currentDigit == 1) // Nếu là "mười"
                    {
                        result += "mười ";
                    }
                    else
                    {
                        result += digits[currentDigit] + " " + units[1] + " ";
                    }
                }
                else if (position % 3 == 0 && position > 0) // Hàng nghìn, triệu, tỷ
                {
                    result += digits[currentDigit] + " " + units[position % 3] + " ";
                    result += units[position / 3 + 2] + " ";
                }
                else // Các trường hợp khác
                {
                    if (currentDigit == 5 && position % 3 == 1 && isPreviousZero)
                    {
                        result += "lăm ";
                    }
                    else
                    {
                        result += digits[currentDigit] + " " + units[position % 3] + " ";
                    }
                }

                isPreviousZero = false;
            }

            // Thêm khoảng trắng trước "đồng" và loại bỏ khoảng trắng thừa
            return result.Trim() + " đồng";
        }

    }
}
