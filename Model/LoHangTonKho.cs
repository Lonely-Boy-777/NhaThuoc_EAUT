using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_Nhom7_CNPM.Model
{
    public class LoHangTonKho
    {
        public string MaCTNK { get; set; }
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public string MaNCC { get; set; } // Thêm lại
        public decimal DonGiaNhap { get; set; } // Thêm lại
        public int SoLuongTon { get; set; }
        public DateTime NSX { get; set; }
        public DateTime HSD { get; set; }
        public string TrangThai { get; set; }
    }
}
