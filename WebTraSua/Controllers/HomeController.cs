using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebTraSua.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult CauHoiThuongGap()
        {
            ViewBag.Title = "Câu hỏi thường gặp";
            return View();
        }
    }
}