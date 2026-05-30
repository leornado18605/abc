using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace WebApplication8.Models
{
    public class ThongKeViewModel
    {
        [DisplayName("Tên hãng")]
        public string TenHang { get; set; }

        [DisplayName("Số lượng sản phẩm")]
        public int SoLuongSanPham { get; set; }
    }
}
