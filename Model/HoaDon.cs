using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_Nhom7_CNPM.Model
{
    public class HoaDon
    {
        public string MaHD { get; set; }
        public string MaTK { get; set; }
        public DateTime NgayBan { get; set; }
        public decimal TongHD { get; set; }
        public string MaKH { get; set; } // Thêm dòng này
        public string PhuongThucThanhToan { get; set; } // Thêm dòng này
    }
}
