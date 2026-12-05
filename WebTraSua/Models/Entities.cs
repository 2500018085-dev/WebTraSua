using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebTraSua.Models
{
    [Table("LoaiSanPham")]
    public class LoaiSanPham
    {
        [Key] public int MaLoai { get; set; }
        [Required, StringLength(100)] public string TenLoai { get; set; }
        public virtual ICollection<SanPham> SanPhams { get; set; }
    }

    [Table("NguoiDung")]
    public class NguoiDung
    {
        [Key] public int MaNguoiDung { get; set; }
        [Required, StringLength(50)] public string TenDangNhap { get; set; }
        [Required, StringLength(64)] public string MatKhau { get; set; }
        [Required, StringLength(100)] public string HoTen { get; set; }
        [StringLength(100)] public string Email { get; set; }
        [Required, StringLength(20)] public string VaiTro { get; set; }
        public DateTime NgayTao { get; set; }
    }

    [Table("SanPham")]
    public class SanPham
    {
        [Key] public int MaSanPham { get; set; }
        public int MaLoai { get; set; }
        [Required, StringLength(100)] public string TenSanPham { get; set; }
        public decimal Gia { get; set; }
        [StringLength(1000)] public string MoTa { get; set; }
        public bool ConBan { get; set; }
        [ForeignKey("MaLoai")] public virtual LoaiSanPham LoaiSanPham { get; set; }
    }

    [Table("GioHang")]
    public class GioHang
    {
        [Key] public int MaGioHang { get; set; }
        public int MaNguoiDung { get; set; }
        public int MaSanPham { get; set; }
        public int SoLuong { get; set; }
        public DateTime NgayThem { get; set; }
        [ForeignKey("MaSanPham")] public virtual SanPham SanPham { get; set; }
    }

    [Table("HoaDon")]
    public class HoaDon
    {
        [Key] public int MaHoaDon { get; set; }
        public int MaNguoiDung { get; set; }
        public DateTime NgayLap { get; set; }
        public decimal TongTien { get; set; }
        [StringLength(30)] public string TrangThai { get; set; }
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    }

    [Table("ChiTietHoaDon")]
    public class ChiTietHoaDon
    {
        [Key] public int MaChiTiet { get; set; }
        public int MaHoaDon { get; set; }
        public int MaSanPham { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal ThanhTien { get; set; }
        [ForeignKey("MaSanPham")] public virtual SanPham SanPham { get; set; }
    }
}