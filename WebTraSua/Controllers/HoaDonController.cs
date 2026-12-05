using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using WebTraSua.Helpers;
using WebTraSua.Models;

namespace WebTraSua.Controllers
{
    [DangNhap]
    public class HoaDonController : Controller
    {
        private MilkTeaContext db = new MilkTeaContext();

        // Lịch sử đơn hàng của chính người đang đăng nhập
        public ActionResult Index()
        {
            int uid = (int)Session["MaNguoiDung"];

            var ds = db.HoaDons
                       .Where(h => h.MaNguoiDung == uid)
                       .OrderByDescending(h => h.NgayLap)
                       .ToList();

            var ids = ds.Select(h => h.MaHoaDon).ToList();
            ViewBag.SoLy = db.ChiTietHoaDons
                             .Where(c => ids.Contains(c.MaHoaDon))
                             .GroupBy(c => c.MaHoaDon)
                             .ToDictionary(g => g.Key, g => g.Sum(c => c.SoLuong));

            return View(ds);
        }

        public ActionResult Details(int id)
        {
            int uid = (int)Session["MaNguoiDung"];
            var hd = db.HoaDons
                       .Include(h => h.ChiTietHoaDons.Select(c => c.SanPham))
                       .FirstOrDefault(h => h.MaHoaDon == id && h.MaNguoiDung == uid);
            if (hd == null) return HttpNotFound();
            return View(hd);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}