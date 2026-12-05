using System;
using System.Linq;
using System.Web.Mvc;
using WebTraSua.Helpers;
using WebTraSua.Models;

namespace WebTraSua.Controllers
{
    public class AccountController : Controller
    {
        private MilkTeaContext db = new MilkTeaContext();

        [HttpGet]
        public ActionResult Login()
        {
            if (Session["MaNguoiDung"] != null) return RedirectToAction("Index", "SanPham");
            return View();
        }

        [HttpPost]
        public ActionResult Login(string tenDangNhap, string matKhau)
        {
            string hash = SecurityHelper.Sha256(matKhau);
            var user = db.NguoiDungs.FirstOrDefault(u => u.TenDangNhap == tenDangNhap && u.MatKhau == hash);

            if (user == null)
            {
                ViewBag.Loi = "Sai tên đăng nhập hoặc mật khẩu";
                return View();
            }

            DangNhapThanhCong(user);
            return RedirectToAction("Index", "SanPham");
        }

        [HttpGet]
        public ActionResult Register()
        {
            if (Session["MaNguoiDung"] != null) return RedirectToAction("Index", "SanPham");
            return View();
        }

        [HttpPost]
        public ActionResult Register(string tenDangNhap, string hoTen, string email, string matKhau, string xacNhanMatKhau)
        {
            tenDangNhap = (tenDangNhap ?? "").Trim();
            hoTen = (hoTen ?? "").Trim();
            email = (email ?? "").Trim();

            ViewBag.TenDangNhap = tenDangNhap;
            ViewBag.HoTen = hoTen;
            ViewBag.Email = email;

            if (tenDangNhap.Length < 3)
            {
                ViewBag.Loi = "Tên đăng nhập phải từ 3 ký tự trở lên.";
                return View();
            }
            if (hoTen.Length == 0)
            {
                ViewBag.Loi = "Vui lòng nhập họ tên.";
                return View();
            }
            if (string.IsNullOrEmpty(matKhau) || matKhau.Length < 6)
            {
                ViewBag.Loi = "Mật khẩu phải từ 6 ký tự trở lên.";
                return View();
            }
            if (matKhau != xacNhanMatKhau)
            {
                ViewBag.Loi = "Mật khẩu xác nhận không khớp.";
                return View();
            }
            if (db.NguoiDungs.Any(u => u.TenDangNhap == tenDangNhap))
            {
                ViewBag.Loi = "Tên đăng nhập đã tồn tại.";
                return View();
            }

            var user = new NguoiDung
            {
                TenDangNhap = tenDangNhap,
                MatKhau = SecurityHelper.Sha256(matKhau),
                HoTen = hoTen,
                Email = email.Length == 0 ? null : email,
                VaiTro = "KhachHang",
                NgayTao = DateTime.Now
            };
            db.NguoiDungs.Add(user);
            db.SaveChanges();

            DangNhapThanhCong(user);
            return RedirectToAction("Index", "SanPham");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "SanPham");
        }

        private void DangNhapThanhCong(NguoiDung user)
        {
            Session["MaNguoiDung"] = user.MaNguoiDung;
            Session["HoTen"] = user.HoTen;
            Session["VaiTro"] = user.VaiTro;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}