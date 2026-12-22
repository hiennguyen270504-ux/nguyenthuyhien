
using System;
using System.ComponentModel.DataAnnotations;

namespace MSSV_HoVaTen.Models;

public class ShippingDetail
{
    public int ID { get; set; }

    [Display(Name = "Họ và tên")]
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    public string Name { get; set; } = string.Empty;

    // Giữ thuộc tính để tương thích với cơ sở dữ liệu hiện tại.
    // Không yêu cầu người mua nhập địa chỉ giao hàng.
    public string Address { get; set; } = string.Empty;

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ Email.")]
    [EmailAddress(ErrorMessage = "Địa chỉ Email không hợp lệ.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Số điện thoại")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    public string Mobile { get; set; } = string.Empty;

    [Display(Name = "Ngày giao")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime ReleaseDate { get; set; }
}
