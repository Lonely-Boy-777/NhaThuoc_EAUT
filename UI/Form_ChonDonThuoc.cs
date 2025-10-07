using BTL_Nhom7_CNPM.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BTL_Nhom7_CNPM.UI
{
    public partial class Form_ChonDonThuoc : Form
    {
        public string MaDonThuocDaChon { get; private set; }

        // Constructor nhận danh sách các đơn thuốc đã nhập
        public Form_ChonDonThuoc(Dictionary<string, DonThuoc> cacDonThuoc)
        {
            InitializeComponent(); // Lỗi này sẽ hết sau khi tạo Form đúng cách

            // Hiển thị các đơn thuốc lên ListBox
            if (cacDonThuoc != null && cacDonThuoc.Any())
            {
                foreach (var don in cacDonThuoc.Values)
                {
                    // Tạo một chuỗi đại diện dễ hiểu cho mỗi đơn
                    string displayText = $"BN: {don.HoTenBenhNhan} - BS: {don.HoTenBacSi} ({don.MaDonThuoc})";
                    lstDonThuoc.Items.Add(new { Text = displayText, Value = don.MaDonThuoc });
                }

                lstDonThuoc.DisplayMember = "Text";
                lstDonThuoc.ValueMember = "Value";

                if (lstDonThuoc.Items.Count > 0)
                {
                    lstDonThuoc.SelectedIndex = 0; // Tự động chọn dòng đầu tiên
                }
            }
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            if (lstDonThuoc.SelectedItem != null)
            {
                // Lấy giá trị từ đối tượng ẩn danh
                var selectedItem = lstDonThuoc.SelectedItem;
                MaDonThuocDaChon = (string)selectedItem.GetType().GetProperty("Value").GetValue(selectedItem, null);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một đơn thuốc.", "Thông báo");
            }
        }

        private void Form_ChonDonThuoc_Load(object sender, EventArgs e)
        {

        }
    }
}