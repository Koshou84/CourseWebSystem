using CourseLibrary.Interface;
using CourseLibrary.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiLearn.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")] // 明確指定只產生JSON格式的輸出
    public class CourseScheduleController : ControllerBase
    {
        private readonly ICourseScheduleService _courseScheduleService;
        public CourseScheduleController(ICourseScheduleService courseScheduleService)
        {
            _courseScheduleService = courseScheduleService;
        }


        // url : api/CourseSchedule
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CourseScheduleModel>>> GetCourse()
        {
            return Ok(await _courseScheduleService.QueryAsync());
        }
    }
}
