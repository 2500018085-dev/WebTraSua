using WebTraSua.Models;
using System;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using WebTraSua.Helpers;
using WebTraSua.Models;

namespace WebTraSua.Controllers
{
    [DangNhap]
    public class GioHangController : Controller
    {
        private MilkTeaContext db = new MilkTeaContext();

        private int MaNguoiDung { get { return (int)Session["MaNguoiDung"]; } }

        public ActionResult Index()
        {
            int uid = MaNguoiDung;
            var ds = db.GioHangs
                       .Include(g => g.SanPham)
                       .Where(g => g.MaNguoiDung == uid)
                       .OrderBy(g => g.NgayThem)
                       .ToList();
            ViewBag.TongTien = ds.Sum(g => g.SoLuong * g.SanPham.Gia);
            return View(ds);
        }

        [HttpPost]
        public ActionResult Them(int maSanPham)
        {
            int uid = MaNguoiDung;
            var sp = db.SanPhams.FirstOrDefault(s => s.MaSanPham == maSanPham && s.ConBan);
            if (sp == null) return HttpNotFound();

            var dong = db.GioHangs.FirstOrDefault(g => g.MaNguoiDung == uid && g.MaSanPham == maSanPham);
            if (dong == null)
            {
                db.GioHangs.Add(new WebTraSua.Models.GioHang
                {
                    MaNguoiDung = uid,
                    MaSanPham = maSanPham,
                    SoLuong = 1,
                    NgayThem = DateTime.Now
                });
            }
            else
            {
                dong.SoLuong++;
            }
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Xoa(int maGioHang)
        {
            int uid = MaNguoiDung;
            var dong = db.GioHangs.FirstOrDefault(g => g.MaGioHang == maGioHang && g.MaNguoiDung == uid);
            if (dong != null)
            {
                db.GioHangs.Remove(dong);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult ThanhToan()
        {
            try
            {
                int maHoaDon = db.Database
                    .SqlQuery<int>("EXEC sp_ThanhToan @MaNguoiDung",
                                   new SqlParameter("@MaNguoiDung", MaNguoiDung))
                    .FirstOrDefault();

                if (maHoaDon == 0)
                {
                    TempData["Loi"] = "Giỏ hàng trống, không thể thanh toán.";
                    return RedirectToAction("Index");
                }
                return RedirectToAction("Details", "HoaDon", new { id = maHoaDon });
            }
            catch (Exception)
            {
                TempData["Loi"] = "Thanh toán thất bại, vui lòng thử lại.";
                return RedirectToAction("Index");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}