using CourseLibrary.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using WebApiLearn.Models;


namespace WebApiLearn.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMemberService _memberService;
        private readonly IJwtHelper _jwtHelper;
        public AuthController(IMemberService memberService, IJwtHelper jwtHelper)
        {
            _memberService = memberService;
            _jwtHelper = jwtHelper;
        }

        //path : api/auth/login
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] WebApiLearn.Models.LoginRequest request)
        {
            //登入
            var member = await _memberService.MemberSignAsync(request.UserName, request.Password);
            if (member == null)
            {
                return Unauthorized(new { message = "Login fail" });
            }

            // 生成 JWT Token
            var response = _jwtHelper.GenerateToken(member);

            return Ok(response);
        }
    }
}
