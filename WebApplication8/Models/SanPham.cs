namespace WebApplication8.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SanPham")]
    public partial class SanPham
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Required(ErrorMessage = "Ban phai nhap ma san pham")]
        [DisplayName("Ma san pham")]
        public int MaSP { get; set; }

        [StringLength(100)]
        [Required(ErrorMessage ="Ban phai nhap ten san pham")]
        [DisplayName("Ten san pham")]
        public string TenSP { get; set; }
        [Required(ErrorMessage = "Ban phai nhap so luong san pham")]
        [DisplayName("So luong")]
        public int? SoLuong { get; set; }
        [Required(ErrorMessage = "Ban phai nhap don gia")]
        [DisplayName("Don gia")]
        public decimal? DonGia { get; set; }

        [StringLength(50)]
        [Required(ErrorMessage = "Ban phai nhap hinh anh")]
        [DisplayName("Hinh anh")]
        public string HinhAnh { get; set; }
        [Required(ErrorMessage = "Ban phai nhapma hang")]
        [DisplayName("Ma hang")]
        public int? MaHang { get; set; }
        [DisplayName("Hang san xuat")]
        public virtual HangSanXuat HangSanXuat { get; set; }
    }
}
