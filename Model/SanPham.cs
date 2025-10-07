using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_Nhom7_CNPM.Model
{
    internal class SanPham
    {
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal GiaBan { get; set; }
        public string PhanLoai { get; set; } 
        public string DonViTinh { get; set; } 

        public int SoLuongTonKho { get; set; }

    }
}
