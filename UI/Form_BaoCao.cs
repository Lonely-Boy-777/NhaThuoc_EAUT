using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BTL_Nhom7_CNPM.DatabaseConnect; // Thay thế bằng namespace kết nối CSDL của bạn

namespace BTL_Nhom7_CNPM.UI
{
    public partial class Form_BaoCao : Form
    {
        public Form_BaoCao()
        {
            InitializeComponent();
        }

        private void Form_BaoCaoDoanhThu_Load(object sender, EventArgs e)
        {
            // Thiết lập giá trị mặc định cho DateTimePicker là tháng hiện tại
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;

            // Cấu hình biểu đồ
            ConfigureChart();
        }

        private void ConfigureChart()
        {
            chartDoanhThuLoiNhuan.Series.Clear();

            // Thêm Series cho Doanh thu
            Series seriesDoanhThu = new Series("Doanh thu")
            {
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.Date,
                Color = System.Drawing.Color.CornflowerBlue,
                IsValueShownAsLabel = true, // Hiển thị giá trị trên cột
                LabelFormat = "N0" // Định dạng số không có phần thập phân
            };

            // Thêm Series cho Lợi nhuận
            Series seriesLoiNhuan = new Series("Lợi nhuận")
            {
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.Date,
                Color = System.Drawing.Color.Orange,
                IsValueShownAsLabel = true,
                LabelFormat = "N0"
            };

            chartDoanhThuLoiNhuan.Series.Add(seriesDoanhThu);
            chartDoanhThuLoiNhuan.Series.Add(seriesLoiNhuan);

            // Cấu hình trục X để hiển thị ngày tháng
            chartDoanhThuLoiNhuan.ChartAreas[0].AxisX.LabelStyle.Format = "dd/MM";
            chartDoanhThuLoiNhuan.ChartAreas[0].AxisX.IntervalType = DateTimeIntervalType.Days;
            chartDoanhThuLoiNhuan.ChartAreas[0].AxisX.Interval = 1;

            // Thêm tiêu đề
            chartDoanhThuLoiNhuan.Titles.Clear();
            chartDoanhThuLoiNhuan.Titles.Add("Biểu đồ Doanh thu và Lợi nhuận");
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddTicks(-1); // Lấy đến cuối ngày

            if (tuNgay > denNgay)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadData(tuNgay, denNgay);
        }

        private void LoadData(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                using (SqlConnection conn = ConnectDatabase.GetConnection())
                {
                    // =============================================================================
                    // CÂU TRUY VẤN ĐÃ ĐƯỢC CẬP NHẬT ĐỂ KHỚP VỚI CSDL CỦA BẠN
                    // Sửa 'GiaNhap' thành 'DonGiaNhap' và thêm join với ChiTietHoaDon để lấy MaCTNK
                    // =============================================================================
                    string query = @"
                SELECT
                    CAST(hd.NgayBan AS DATE) AS Ngay,
                    SUM(cthd.ThanhTien) AS TongDoanhThu,
                    SUM(cthd.SLBan * ISNULL(nk.DonGiaNhap, 0)) AS TongGiaVon
                FROM HoaDon hd
                JOIN ChiTietHoaDon cthd ON hd.MaHD = cthd.MaHD
                -- Join trực tiếp với NhapKho qua MaCTNK có trong ChiTietHoaDon
                LEFT JOIN NhapKho nk ON cthd.MaCTNK = nk.MaCTNK 
                WHERE hd.NgayBan BETWEEN @TuNgay AND @DenNgay
                GROUP BY CAST(hd.NgayBan AS DATE)
                ORDER BY Ngay;";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                    cmd.Parameters.AddWithValue("@DenNgay", denNgay);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Thêm cột Lợi nhuận và tính toán
                    dt.Columns.Add("LoiNhuan", typeof(decimal));
                    foreach (DataRow row in dt.Rows)
                    {
                        decimal doanhThu = Convert.ToDecimal(row["TongDoanhThu"]);
                        decimal giaVon = Convert.ToDecimal(row["TongGiaVon"]);
                        row["LoiNhuan"] = doanhThu - giaVon;
                    }

                    // Hiển thị dữ liệu lên DataGridView
                    dgvBaoCao.DataSource = dt;
                    FormatDataGridView();

                    // Cập nhật các thông số tổng quan
                    UpdateSummary(dt);

                    // Cập nhật biểu đồ
                    UpdateChart(dt);
                }
            }
            catch (Exception ex)
            {
                // Hiển thị chi tiết lỗi từ SQL Server để dễ dàng chẩn đoán
                MessageBox.Show("Lỗi truy vấn CSDL: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FormatDataGridView()
        {
            dgvBaoCao.Columns["Ngay"].HeaderText = "Ngày";
            dgvBaoCao.Columns["TongDoanhThu"].HeaderText = "Tổng Doanh thu";
            dgvBaoCao.Columns["TongGiaVon"].HeaderText = "Tổng Giá vốn";
            dgvBaoCao.Columns["LoiNhuan"].HeaderText = "Lợi nhuận";

            // Định dạng tiền tệ
            dgvBaoCao.Columns["TongDoanhThu"].DefaultCellStyle.Format = "N0";
            dgvBaoCao.Columns["TongGiaVon"].DefaultCellStyle.Format = "N0";
            dgvBaoCao.Columns["LoiNhuan"].DefaultCellStyle.Format = "N0";
        }

        private void UpdateSummary(DataTable dt)
        {
            decimal tongDoanhThu = dt.Compute("SUM(TongDoanhThu)", string.Empty) is DBNull ? 0 : Convert.ToDecimal(dt.Compute("SUM(TongDoanhThu)", string.Empty));
            decimal tongGiaVon = dt.Compute("SUM(TongGiaVon)", string.Empty) is DBNull ? 0 : Convert.ToDecimal(dt.Compute("SUM(TongGiaVon)", string.Empty));
            decimal loiNhuan = tongDoanhThu - tongGiaVon;

            // Sử dụng CultureInfo để định dạng số theo kiểu Việt Nam
            CultureInfo viVn = new CultureInfo("vi-VN");
            lblTongDoanhThu.Text = tongDoanhThu.ToString("c0", viVn);
            lblTongGiaVon.Text = tongGiaVon.ToString("c0", viVn);
            lblLoiNhuan.Text = loiNhuan.ToString("c0", viVn);
        }

        private void UpdateChart(DataTable dt)
        {
            chartDoanhThuLoiNhuan.Series["Doanh thu"].Points.Clear();
            chartDoanhThuLoiNhuan.Series["Lợi nhuận"].Points.Clear();

            foreach (DataRow row in dt.Rows)
            {
                DateTime ngay = Convert.ToDateTime(row["Ngay"]);
                decimal doanhThu = Convert.ToDecimal(row["TongDoanhThu"]);
                decimal loiNhuan = Convert.ToDecimal(row["LoiNhuan"]);

                chartDoanhThuLoiNhuan.Series["Doanh thu"].Points.AddXY(ngay, doanhThu);
                chartDoanhThuLoiNhuan.Series["Lợi nhuận"].Points.AddXY(ngay, loiNhuan);
            }
        }
    }
}