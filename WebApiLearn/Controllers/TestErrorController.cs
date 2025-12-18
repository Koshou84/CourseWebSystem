using Microsoft.AspNetCore.Mvc;

namespace WebApiLearn.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestErrorController : ControllerBase
    {
        /// <summary>
        /// 測試全域例外處理 - 拋出一般例外
        /// </summary>
        /// <returns></returns>
        [HttpGet("throw-exception")]
        public IActionResult ThrowException()
        {
            throw new Exception("這是一個測試用的例外!");
        }

        /// <summary>
        /// 測試全域例外處理 - 拋出 ArgumentException
        /// </summary>
        /// <returns></returns>
        [HttpGet("throw-argument-exception")]
        public IActionResult ThrowArgumentException()
        {
            throw new ArgumentException("參數錯誤的例外");
        }

        /// <summary>
        /// 測試全域例外處理 - 拋出 NullReferenceException
        /// </summary>
        /// <returns></returns>
        [HttpGet("throw-null-exception")]
        public IActionResult ThrowNullException()
        {
            string? text = null;
            return Ok(text.Length); // 這會拋出 NullReferenceException
        }

        /// <summary>
        /// 正常的 API (不會拋出例外)
        /// </summary>
        /// <returns></returns>
        [HttpGet("normal")]
        public IActionResult Normal()
        {
            return Ok(new { Message = "這是正常的 API 回應" });
        }
    }
}
