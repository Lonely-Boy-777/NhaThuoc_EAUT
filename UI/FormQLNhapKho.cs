using BTL_Nhom7_CNPM.DAO;
using BTL_Nhom7_CNPM.Model;
using OfficeOpenXml; // Thư viện EPPlus
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Windows.Forms;
namespace BTL_Nhom7_CNPM.UI
{
    public partial class FormQLNhapKho : Form
    {
        private bool isAdding = false;
        private bool isEditing = false;

        public FormQLNhapKho()
        {
            InitializeComponent();
            dtp_NSX.Format = DateTimePickerFormat.Custom;
            dtp_NSX.CustomFormat = "dd/MM/yyyy";
            dtp_HSD.Format = DateTimePickerFormat.Custom;
            dtp_HSD.CustomFormat = "dd/MM/yyyy";
            dgv_CTNK.CellClick += dgv_CTNK_CellClick;
        }

        private void FormQLNhapKho_Load(object sender, EventArgs e)
        {
            try
            {
                dgv_CTNK.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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
                dgv_CTNK.DataSource = NhapKhoDAO.GetNhapKhoList();
                dgv_CTNK.Columns["MaCTNK"].HeaderText = "Mã nhập kho";
                dgv_CTNK.Columns["MaNCC"].HeaderText = "Mã NCC";
                dgv_CTNK.Columns["MaSP"].HeaderText = "Mã SP";
                dgv_CTNK.Columns["SLNhap"].HeaderText = "Số lượng nhập";
                dgv_CTNK.Columns["DonGiaNhap"].HeaderText = "Đơn giá nhập";
                dgv_CTNK.Columns["NSX"].HeaderText = "Ngày sản xuất";
                dgv_CTNK.Columns["HSD"].HeaderText = "Hạn sử dụng";
                ResetForm();
                UpdateButtonState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lại dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_them_Click(object sender, EventArgs e)
        {
            try
            {
               
                isAdding = true;
                isEditing = false;
                EnableFields(true);
                ClearFields();
                UpdateButtonState();
                txt_MaCTNK.Text = NhapKhoDAO.GenerateMaCTNK();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi vào chế độ thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgv_CTNK.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Chưa chọn nhập kho để sửa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                isAdding = false;
                isEditing = true;
                EnableFields(true);
                FillFormWithData();
                UpdateButtonState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi vào chế độ sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_luu_Click(object sender, EventArgs e)
        {
            try
            {
                string maCTNK = txt_MaCTNK.Text.Trim();

                if (isAdding)
                 {
                     maCTNK = NhapKhoDAO.GenerateMaCTNK();
                     txt_MaCTNK.Text = maCTNK; 
                 }
                // Hiển thị hộp thoại xác nhận
                var result = MessageBox.Show("Bạn có chắc chắn muốn lưu dữ liệu?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (isAdding)
                    {
                        if (string.IsNullOrEmpty(txt_MaCTNK.Text) || string.IsNullOrEmpty(txt_MaNCC.Text))
                        {
                            MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (NhapKhoDAO.IsMaCTNKExists(txt_MaCTNK.Text))
                        {
                            MessageBox.Show("Mã nhập kho đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        var nhapKho = new NhapKho
                        {
                           
                             MaCTNK = txt_MaCTNK.Text,
                            MaNCC = txt_MaNCC.Text,
                            MaSP = txt_MaSP.Text,
                            SLNhap = int.Parse(txt_SoLuong.Text),
                            DonGiaNhap = decimal.Parse(txt_DonGiaNhap.Text),
                            NSX = dtp_NSX.Value,
                            HSD = dtp_HSD.Value
                        };

                        NhapKhoDAO.SaveNhapKho(nhapKho);
                        LoadData();
                        ResetForm();
                    }
                    else if (isEditing)
                    {
                        var nhapKho = new NhapKho
                        {
                            MaCTNK = txt_MaCTNK.Text,
                            MaNCC = txt_MaNCC.Text,
                            MaSP = txt_MaSP.Text,
                            SLNhap = int.Parse(txt_SoLuong.Text),
                            DonGiaNhap = decimal.Parse(txt_DonGiaNhap.Text),
                            NSX = dtp_NSX.Value,
                            HSD = dtp_HSD.Value
                        };

                        NhapKhoDAO.UpdateNhapKho(nhapKho);
                        LoadData();
                        ResetForm();
                    }

                    EnableFields(false);
                    UpdateButtonState();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            
            try

            {
                if (dgv_CTNK.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Chưa chọn nhập kho để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Hiển thị hộp thoại xác nhận
                var result = MessageBox.Show("Bạn có chắc chắn muốn xóa bản ghi này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    var maCTNK = dgv_CTNK.SelectedRows[0].Cells["MaCTNK"].Value.ToString();
                    NhapKhoDAO.DeleteNhapKho(maCTNK);
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgv_CTNK_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (isAdding || isEditing)
                {
                    MessageBox.Show("Vui lòng hoàn tất thao tác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (e.RowIndex >= 0)
                {
                    var row = dgv_CTNK.Rows[e.RowIndex];
                    txt_MaCTNK.Text = row.Cells["MaCTNK"].Value.ToString();
                    txt_MaNCC.Text = row.Cells["MaNCC"].Value.ToString();
                    txt_MaSP.Text = row.Cells["MaSP"].Value.ToString();
                    txt_SoLuong.Text = row.Cells["SLNhap"].Value.ToString();
                    txt_DonGiaNhap.Text = row.Cells["DonGiaNhap"].Value.ToString();
                    dtp_NSX.Value = (DateTime)row.Cells["NSX"].Value;
                    dtp_HSD.Value = (DateTime)row.Cells["HSD"].Value;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chọn dòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnableFields(bool enable)
        {
            txt_MaCTNK.Enabled = false;
            txt_MaNCC.Enabled = enable;
            txt_MaSP.Enabled = enable;
            txt_SoLuong.Enabled = enable;
            txt_DonGiaNhap.Enabled = enable;
            dtp_NSX.Enabled = enable;
            dtp_HSD.Enabled = enable;
        }

        private void ClearFields()
        {
            txt_MaCTNK.Clear();
            txt_MaNCC.Clear();
            txt_MaSP.Clear();
            txt_SoLuong.Clear();
            txt_DonGiaNhap.Clear();
            dtp_NSX.Value = DateTime.Now;
            dtp_HSD.Value = DateTime.Now;
        }

        private void ResetForm()
        {
            isAdding = false;
            isEditing = false;
            EnableFields(false);
            ClearFields();
            UpdateButtonState();
        }

        private void UpdateButtonState()
        {
            if (!isAdding && !isEditing)
            {
                btn_them.Enabled = true;
                btn_sua.Enabled = true;
                btn_xoa.Enabled = true;
                btn_luu.Enabled = false;
                btn_huy.Enabled = false;
            }
            else
            {
                btn_them.Enabled = false;
                btn_sua.Enabled = false;
                btn_xoa.Enabled = false;
                btn_luu.Enabled = true;
                btn_huy.Enabled = true;
            }
        }

        private void FillFormWithData()
        {
            if (dgv_CTNK.SelectedRows.Count > 0)
            {
                var row = dgv_CTNK.SelectedRows[0];
                txt_MaCTNK.Text = row.Cells["MaCTNK"].Value.ToString();
                txt_MaNCC.Text = row.Cells["MaNCC"].Value.ToString();
                txt_MaSP.Text = row.Cells["MaSP"].Value.ToString();
                txt_SoLuong.Text = row.Cells["SLNhap"].Value.ToString();
                txt_DonGiaNhap.Text = row.Cells["DonGiaNhap"].Value.ToString();
                dtp_NSX.Value = (DateTime)row.Cells["NSX"].Value;
                dtp_HSD.Value = (DateTime)row.Cells["HSD"].Value;
            }
        }

        private void btn_huy_Click(object sender, EventArgs e)
        {
            try
            {
                // Hiển thị hộp thoại xác nhận
                var result = MessageBox.Show("Bạn có chắc chắn muốn hủy thao tác?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    ResetForm();
                    LoadData();
                    UpdateButtonState();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hủy thao tác: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    

        private void btn_nhaplai_Click(object sender, EventArgs e)
        {
            try
            {
                // Hiển thị hộp thoại xác nhận
                var result = MessageBox.Show("Bạn có chắc chắn muốn nhập lại dữ liệu?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nhập lại dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btn_import_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx;*.xls",
                Title = "Chọn file Excel để import"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                var danhSachNhapKho = new List<NhapKho>();

                // --- BƯỚC 1: ĐỌC VÀ CHUYỂN ĐỔI DỮ LIỆU TỪ FILE EXCEL ---
                try
                {
                    using (var package = new ExcelPackage(new FileInfo(filePath)))
                    {
                        ExcelWorksheet worksheet = package.Workbook.Worksheets.FirstOrDefault();
                        if (worksheet == null)
                        {
                            MessageBox.Show("File Excel không có sheet nào.", "Lỗi File", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        int rowCount = worksheet.Dimension.Rows;
                        for (int row = 2; row <= rowCount; row++)
                        {
                            // Bỏ qua nếu dòng trống
                            if (worksheet.Cells[row, 1].Value == null || string.IsNullOrWhiteSpace(worksheet.Cells[row, 1].Value.ToString())) continue;

                            try
                            {
                                var nhapKho = new NhapKho
                                {
                                    MaNCC = worksheet.Cells[row, 1].Value?.ToString().Trim(),
                                    MaSP = worksheet.Cells[row, 2].Value?.ToString().Trim(),
                                    SLNhap = Convert.ToInt32(worksheet.Cells[row, 3].Value),
                                    DonGiaNhap = Convert.ToDecimal(worksheet.Cells[row, 4].Value),
                                    NSX = worksheet.Cells[row, 5].Value is double oADateNSX ? DateTime.FromOADate(oADateNSX) : Convert.ToDateTime(worksheet.Cells[row, 5].Value),
                                    HSD = worksheet.Cells[row, 6].Value is double oADateHSD ? DateTime.FromOADate(oADateHSD) : Convert.ToDateTime(worksheet.Cells[row, 6].Value)
                                };
                                danhSachNhapKho.Add(nhapKho);
                            }
                            catch (Exception ex)
                            {
                                // Ghi log chi tiết về lỗi chuyển đổi dữ liệu tại từng dòng
                                string logMessage = $"Lỗi đọc dữ liệu dòng {row}: {ex.Message}\nStack Trace: {ex.StackTrace}";
                                // Ghi ra file hoặc hiển thị (ví dụ)
                                Console.WriteLine(logMessage);
                                MessageBox.Show(logMessage, "Lỗi Định Dạng Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return; // Dừng lại ngay khi có lỗi định dạng
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    string logMessage = $"Lỗi nghiêm trọng khi đọc file: {ex.Message}\nStack Trace: {ex.StackTrace}";
                    Console.WriteLine(logMessage);
                    MessageBox.Show(logMessage, "Lỗi Import", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // --- BƯỚC 2: XÁC THỰC DỮ LIỆU VỚI DATABASE ---
                if (!danhSachNhapKho.Any())
                {
                    MessageBox.Show("Không tìm thấy dữ liệu hợp lệ nào trong file.", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var maSPKhongTonTai = NhapKhoDAO.KiemTraSanPhamTonTai(danhSachNhapKho.Select(nk => nk.MaSP).ToList());
                var maNCChongTonTai = NhapKhoDAO.KiemTraNhaCungCapTonTai(danhSachNhapKho.Select(nk => nk.MaNCC).ToList());

                if (maSPKhongTonTai.Any() || maNCChongTonTai.Any())
                {
                    string errorReport = "Dữ liệu không hợp lệ:\n";
                    if (maSPKhongTonTai.Any()) errorReport += "\nCác Mã Sản Phẩm sau không tồn tại: " + string.Join(", ", maSPKhongTonTai);
                    if (maNCChongTonTai.Any()) errorReport += "\nCác Mã NCC sau không tồn tại: " + string.Join(", ", maNCChongTonTai);
                    MessageBox.Show(errorReport, "Lỗi Dữ Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // --- BƯỚC 3: LƯU DỮ LIỆU VÀO DATABASE ---
                var result = MessageBox.Show($"Tìm thấy {danhSachNhapKho.Count} bản ghi hợp lệ. Bạn có muốn import không?", "Xác Nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // Gán mã CTNK duy nhất cho mỗi bản ghi ngay trước khi lưu
                        foreach (var nk in danhSachNhapKho)
                        {
                            nk.MaCTNK = NhapKhoDAO.GenerateMaCTNK();
                        }
                        NhapKhoDAO.SaveNhapKhoFromList(danhSachNhapKho);
                        MessageBox.Show("Import thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    catch (SqlException sqlEx)
                    {
                        // Bổ sung log chi tiết cho lỗi SQL
                        string logMessage = $"SQL Error Number: {sqlEx.Number}\nMessage: {sqlEx.Message}\nStack Trace: {sqlEx.StackTrace}";
                        Console.WriteLine(logMessage);
                        MessageBox.Show("Lỗi khi lưu vào cơ sở dữ liệu:\n" + logMessage, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        // Bổ sung log chi tiết cho các lỗi khác
                        string logMessage = $"An unexpected error occurred: {ex.Message}\nStack Trace: {ex.StackTrace}";
                        Console.WriteLine(logMessage);
                        MessageBox.Show(logMessage, "Lỗi Không Xác Định", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
