
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MSSV_HoVaTen.Models;

public class HoaDon
{
    public HoaDon()
    {
        ChiTietHoaDons = new List<ChiTietHoaDon>();
    }

    [Key]
    public int MaHoaDon { get; set; }

    public IList<ChiTietHoaDon> ChiTietHoaDons { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TongTien { get; set; }

    public DateTime NgayLap { get; set; }

    public int? MaKhachHang { get; set; }

    [Display(Name = "Phương thức thanh toán")]
    [MaxLength(50)]
    public string PhuongThucThanhToan { get; set; } = "ChuyenKhoan";
}
