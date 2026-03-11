using Microsoft.AspNetCore.Mvc;
using Project.Models;
// ไม่ต้องใช้ Service ในนี้แล้ว เพราะ API เป็นคนทำ
// using Project.Services; 

namespace Project.Controllers
{
    public class ActivityManagerLoginController : Controller
    {
        // กำหนด Path ของ View ให้ชัดเจน
        private const string LoginViewPath = "~/Views/Home/LoginManager.cshtml";

        // GET: /ActivityManagerLogin/Login
        [HttpGet]
        public IActionResult Login()
        {
            // ถ้า Login อยู่แล้ว ให้ดีดไปหน้า Dashboard เลย
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Activity");
            }

            // ส่งหน้า View เปล่าๆ ไป
            return View(LoginViewPath);
        }

        // ลบ POST Login และ Logout ออกจากที่นี่ได้เลย 
        // เพราะเราจะยิงไปที่ API Controller แทน
    }
}
