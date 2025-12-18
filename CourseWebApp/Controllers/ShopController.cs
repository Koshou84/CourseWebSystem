using CourseLibrary.Interface;
using CourseWebApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CourseWebApp.Controllers
{
    public class ShopController : Controller
    {
        private readonly IShopService _shopService;
        public ShopController(IShopService shopService)
        {
            _shopService = shopService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var shopList = await _shopService.GetShopOrderListAsync(Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value));
            var vm = new List<StuCourseScheduleViewModel>();
            foreach (var item in shopList)
            {
                vm.Add(new StuCourseScheduleViewModel
                {
                    Id = item.Id,
                    CourseName = item.CourseName,
                    TeacherName = item.TeacherName,
                    CourseDate = $"{item.CourseStartDate} ~ {item.CourseEndDate}"
                });
            }

            return View(vm);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ShopOrder(Guid scheduleid)
        {
            var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier).Value;

            var result = await _shopService.AddShopOrderAsync(Guid.Parse(currentUserId), scheduleid);

            TempData["ShopOrderMessage"] = result ? "登記成功" : "重覆登記課程";

            return RedirectToAction("index", "home");
        }


        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteShopOrder(Guid stuScheduleId)
        {
            var result = await _shopService.DelShopOrderAsync(stuScheduleId);
            TempData["ShopOrderMessage"] = result ? "刪除成功" : "刪除失敗";
            return RedirectToAction("index");
        }
    }
}
