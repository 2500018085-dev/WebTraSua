using System.Linq;
using System.Net;
using System.Web.Mvc;
using WebTraSua.Models;

namespace WebTraSua.Controllers
{
    public class SanPhamController : Controller
    {
        private MilkTeaContext db = new MilkTeaContext();

        public ActionResult Index(int? loai)
        {
            var q = db.SanPhams.Where(s => s.ConBan);
            if (loai.HasValue)
            {
                int ml = loai.Value;
                q = q.Where(s => s.MaLoai == ml);
            }

            ViewBag.Loais = db.LoaiSanPhams.OrderBy(l => l.MaLoai).ToList();
            ViewBag.Loai = loai;

            var ds = q.ToList()
                      .GroupBy(s => s.TenSanPham.Trim().ToLower())
                      .Select(g => g.OrderByDescending(x => x.MaSanPham).First())
                      .OrderBy(s => s.MaLoai).ThenBy(s => s.TenSanPham)
                      .ToList();
            return View(ds);
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var sp = db.SanPhams.FirstOrDefault(s => s.MaSanPham == id && s.ConBan);
            if (sp == null) return HttpNotFound();
            return View(sp);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}