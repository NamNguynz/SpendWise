using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SpendWise.Backend.Models.Entities;
using SpendWise.Backend.Services;

namespace SpendWise.Backend.Controllers
{
    public class RegisterRequest
    {
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
    public class LoginRequest
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var result = await _authService.RegisterAsync(request.UserName, request.FullName, request.Password);
            if (result.Succeeded)
            {
                return Ok(new { message = "Đăng ký tài khoản thành công" });
            }
            return BadRequest(result.Errors);
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _authService.LoginAsync(request.UserName, request.Password);
            if (result.Succeeded)
            {
                return Ok(new { message = "Đăng nhập thành công" });
            }
            return Unauthorized(new { message = "Thông tin đăng nhập không hợp lệ" });
        }

        [HttpPost]
        [Route("logout")]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return Ok(new { message = "Đăng xuất thành công" });
        }

        [HttpPost("/auth/login-form")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> LoginForm([FromForm] string userName, [FromForm] string password)
        {
            var result = await _authService.LoginAsync(userName, password);
            if (result.Succeeded)
            {
                return Redirect("/");
            }
            return Redirect("/login?error=invalid");
        }

        [HttpPost("/auth/register-form")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> RegisterForm([FromForm] string userName, [FromForm] string fullName, [FromForm] string password)
        {
            var registerResult = await _authService.RegisterAsync(userName, fullName, password);
            if (!registerResult.Succeeded)
            {
                var msg = string.Join(" ", registerResult.Errors.Select(e => e.Description));
                return Redirect("/login?mode=register&error=" + Uri.EscapeDataString(msg));
            }

            var loginResult = await _authService.LoginAsync(userName, password);
            if (loginResult.Succeeded)
            {
                return Redirect("/");
            }
            return Redirect("/login?registered=1");
        }

        [HttpPost("/auth/logout-form")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> LogoutForm()
        {
            await _authService.LogoutAsync();
            return Redirect("/login");
        }
    }
}
