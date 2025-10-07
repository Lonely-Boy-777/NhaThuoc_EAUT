using System;
using System.Drawing;
using System.Windows.Forms;
using BTL_Nhom7_CNPM.DAO; // Đảm bảo using DAO

namespace BTL_Nhom7_CNPM.UI
{
    public partial class Form_ChonLoSanPham : Form
    {
        // Các thuộc tính public để Form Bán hàng có thể lấy giá trị
        public string MaCTNKDaChon { get; private set; }
        public int SoLuongBan { get; private set; }

        private readonly string maSP;

        public Form_ChonLoSanPham(string maSP, string tenSP)
        {
            InitializeComponent();
            this.maSP = maSP;
            this.Text = "Chọn lô cho sản phẩm: " + tenSP; // Hiển thị tên SP trên tiêu đề form
        }

        private void Form_ChonLoSanPham_Load(object sender, EventArgs e)
        {
            try
            {
                // Tải danh sách các lô còn hàng của sản phẩm
                var danhSachLo = BanHangDAO.LayDanhSachLoTheoSanPham(maSP);
                dgvDanhSachLo.DataSource = danhSachLo;

                // Gán sự kiện để tô màu
                dgvDanhSachLo.CellFormatting += dgvDanhSachLo_CellFormatting;

                // Cấu hình DataGridView
                if (dgvDanhSachLo.Columns.Count > 0)
                {
                    dgvDanhSachLo.Columns["MaCTNK"].HeaderText = "Mã Lô";
                    dgvDanhSachLo.Columns["SoLuongTon"].HeaderText = "Tồn Kho";
                    dgvDanhSachLo.Columns["HSD"].HeaderText = "Hạn Dùng";
                    dgvDanhSachLo.Columns["HSD"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgvDanhSachLo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách lô: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (dgvDanhSachLo.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một lô sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedRow = dgvDanhSachLo.CurrentRow;
            DateTime hsd = (DateTime)selectedRow.Cells["HSD"].Value;

            // === NGĂN CHẶN BÁN HÀNG HẾT HẠN ===
            if (hsd < DateTime.Today)
            {
                MessageBox.Show("Không thể bán sản phẩm đã hết hạn sử dụng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int soLuongTon = (int)selectedRow.Cells["SoLuongTon"].Value;
            int soLuongMua = (int)numSoLuongBan.Value;

            if (soLuongMua <= 0)
            {
                MessageBox.Show("Số lượng bán phải lớn hơn 0.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (soLuongMua > soLuongTon)
            {
                MessageBox.Show($"Số lượng bán ({soLuongMua}) không được vượt quá số lượng tồn kho của lô ({soLuongTon}).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Gán giá trị vào các thuộc tính public để form chính lấy
            this.MaCTNKDaChon = selectedRow.Cells["MaCTNK"].Value.ToString();
            this.SoLuongBan = soLuongMua;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // === HÀM TÔ MÀU CẢNH BÁO ===
        private void dgvDanhSachLo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvDanhSachLo.Rows[e.RowIndex];
            DateTime hsd = (DateTime)row.Cells["HSD"].Value;
            Font boldFont = new Font(e.CellStyle.Font, FontStyle.Bold);

            if (hsd < DateTime.Today)
            {
                row.DefaultCellStyle.BackColor = Color.Black;
                row.DefaultCellStyle.ForeColor = Color.White;
                row.DefaultCellStyle.Font = boldFont;
            }
            else if (hsd < DateTime.Today.AddMonths(1))
            {
                row.DefaultCellStyle.BackColor = Color.Firebrick;
                row.DefaultCellStyle.ForeColor = Color.White;
                row.DefaultCellStyle.Font = boldFont;
            }
            else if (hsd < DateTime.Today.AddMonths(3))
            {
                row.DefaultCellStyle.BackColor = Color.Gold;
            }
        }
    }
}