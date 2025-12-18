using CourseLibrary.Interface;
using CourseLibrary.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApiLearn.Models;

namespace WebApiLearn.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")] // 明確指定只產生JSON格式的輸出
    public class ShopController : ControllerBase
    {
        private readonly IShopService _shopService;
        public ShopController(IShopService shopService)
        {
            _shopService = shopService;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShopOrderModel>>> GetShopOrder()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return BadRequest(new { errorCode = "E03", message = "使用者識別碼錯誤" });
            }
            var shopList = await _shopService.GetShopOrderListAsync(Guid.Parse(userId));
            return Ok(shopList);
        }


        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ShopOrder(ShopCourseRequestModel requestModel)
        {
            //從jwt取得userid
            //在 ASP.NET Core 裡，只要你的 JWT 有正確驗證進來，可以直接取得 HttpContext.User 物件
            //當 JWT Token 被解開的時候，ASP.NET Core 的 JWT middleware （就是 AddAuthentication().AddJwtBearer() ）
            //會自動把某些標準的 Claim 做「映射（mapping）」！
            //也就是說，系統在解讀 token 時，偷偷幫你把 "sub" 轉成了.NET 內建的標準 claim type ClaimTypes.NameIdentifier！
            //var userId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value; //取不到
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value; //取的到

            if (userId == null || Guid.Parse(userId) != requestModel.StuId)
            {
                return BadRequest(new { errorCode = "E02", message = "登記課程失敗(使用者識別碼不相符)" });
            }

            var result = await _shopService.AddShopOrderAsync(Guid.Parse(userId), requestModel.ScheduleId);
            if (!result)
            {
                return BadRequest(new { errorCode = "E01", message = "登記課程失敗" });
            }
            return Ok(requestModel);
        }

        [Authorize]
        [HttpDelete("{studentScheduleId}")]
        public async Task<IActionResult> DeleteCourse(Guid studentScheduleId)
        {
            // 1. 驗證使用者身份
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized(new { errorCode = "E04", message = "使用者未授權" });
            }

            // 2. 執行刪除
            var result = await _shopService.DelShopOrderAsync(studentScheduleId);
            if (!result)
            {
                return BadRequest(new { errorCode = "E06", message = "取消課程失敗" });
            }

            // 3. 回傳 204 No Content (RESTful 標準做法)
            return NoContent();
            //return Ok(); // 或者回傳 200 OK 也可以，但 RESTful 標準建議刪除成功回傳 204 No Content
        }
    }
}
