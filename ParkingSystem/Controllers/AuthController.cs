using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using ParkingSystem.BLL.Services;
using ParkingSystem.DAL.Models;
using ParkingSystem.Models;
using System.Security.Claims;
using System.Threading.Tasks;

public class AuthController : Controller
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    // GET: Login Page
    public IActionResult Login() => View();

    // POST: Login
    [HttpPost]
    public async Task<IActionResult> Login(LoginDTO dto)
    {
        var user = await _userService.LoginAsync(dto.Name!, dto.Password!);

        if (user == null)
        {
            ViewBag.Error = "Invalid username or password.";
            return View();
        }

        // Create Claims
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Name),
            new Claim("UserId", user.Id.ToString()),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var identity = new ClaimsIdentity(claims, "AuthCookie");
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            "AuthCookie",
            principal,
            new AuthenticationProperties { IsPersistent = true }
        );

        return RedirectToAction("Index", "Dashboard");
    }

    // GET: Register
    public IActionResult Register() => View();

    // POST: Register
    [HttpPost]
    public async Task<IActionResult> Register(RegisterDTO dto)
    {
        var user = new User
        {
            Name = dto.Name!,
            Password = dto.Password!,
            Role = dto.Role!
        };

        await _userService.AddUserAsync(user);

        return RedirectToAction("Login");
    }

    // Logout
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("AuthCookie");
        return RedirectToAction("Login");
    }

    // Access Denied
    public IActionResult Denied() => View();
}
