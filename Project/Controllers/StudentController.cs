using Microsoft.AspNetCore.Mvc;
using Project.Models;

namespace Project.Controllers
{
    public class StudentController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            // ✅ เช็ค Cookie แทน Session
            var username = Request.Cookies["Username"];

            if (!string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Participate");
            }

            return View("LoginStudent");
        }

        [HttpGet]
        public IActionResult Participate(int? activityId)
        {
            // ✅ อ่าน Cookie
            var username = Request.Cookies["Username"];
            var fullName = Request.Cookies["FullName"];

            // ถ้าไม่มี Cookie = ยังไม่ได้ Login
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login");
            }

            // ✅ ส่ง FullName ไปให้ View
            ViewBag.FullName = fullName ?? "นักศึกษา";

            return View("Participate");
        }

        [HttpGet]
        public IActionResult ViewActivityInfo()
        {
            // ✅ อ่าน Cookie
            var username = Request.Cookies["Username"];
            var fullName = Request.Cookies["FullName"];

            // ถ้าไม่มี Cookie = ยังไม่ได้ Login
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login");
            }

            // ✅ ส่ง FullName ไปให้ View
            ViewBag.FullName = fullName ?? "นักศึกษา";

            return View();
        }
    }
}