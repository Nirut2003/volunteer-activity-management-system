using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Project.Controllers
{
    [Authorize(Roles = "Manager")]
    public class ActivityInfoController : Controller
    {
        // GET: /ActivityInfo/Add
        [HttpGet]
        public IActionResult Add()
        {
            // ะบุ path ของ View ที่ถูกต้อง
            return View("~/Views/Activity/AddActivityInfo.cshtml");
        }
    }
}