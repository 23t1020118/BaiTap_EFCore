using System.ComponentModel.DataAnnotations;

namespace QuanLySinhVien.Models;

public class SinhVien
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string MaSo { get; set; } = "";

    [Required, MaxLength(100)]
    public string HoTen { get; set; } = "";

    public DateOnly NgaySinh { get; set; }
    public double DiemTrungBinh { get; set; }
    public bool DaTotNghiep { get; set; } = false;
}