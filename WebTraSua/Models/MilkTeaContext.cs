using System.Data.Entity;

namespace WebTraSua.Models
{
    public class MilkTeaContext : DbContext
    {
        public MilkTeaContext() : base("name=MilkTeaContext")
        {
            Database.SetInitializer<MilkTeaContext>(null);
        }

        public DbSet<LoaiSanPham> LoaiSanPhams { get; set; }
        public DbSet<NguoiDung> NguoiDungs { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<GioHang> GioHangs { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    }
}