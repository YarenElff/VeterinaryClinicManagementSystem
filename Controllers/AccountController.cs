using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.Models;
using VeterinaryClinicManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace VeterinaryClinicManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Register(RegisterViewModel model)
{
    if (!ModelState.IsValid)
    {
        return View(model);
    }

    var adminEmail = HttpContext.RequestServices
        .GetRequiredService<IConfiguration>()["Admin:Email"];

    if (string.Equals(model.Email, adminEmail,
        StringComparison.OrdinalIgnoreCase))
    {
        ModelState.AddModelError("Email",
            "Bu e-posta adresi kullanılamaz.");

        return View(model);
    }

    var user = new ApplicationUser
    {
        FirstName = model.FirstName,
        LastName = model.LastName,
        UserName = model.Email,
        Email = model.Email
    };

    var result = await _userManager.CreateAsync(
        user, model.Password);

    if (result.Succeeded)
    {
        var roleResult = await _userManager.AddToRoleAsync(
            user, "Uye");

        if (roleResult.Succeeded)
        {
            return RedirectToAction("Login");
        }

        var deleteResult = await _userManager.DeleteAsync(user);

        if (!deleteResult.Succeeded)
        {
            throw new InvalidOperationException(
                "Başarısız kayıt işlemi geri alınamadı.");
        }

        ModelState.AddModelError(string.Empty,
            "Kullanıcı rolü atanamadı.");
    }
    else
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(
                string.Empty, error.Description);
        }
    }

    return View(model);
}
[HttpGet]
public IActionResult Login()
{
    return View();
}
public IActionResult AccessDenied()
{
    Response.StatusCode = 403;
    return View();
}

[HttpPost]
[Authorize]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Logout()
{
    await _signInManager.SignOutAsync();

    return RedirectToAction("Index", "Home");
}
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Login(LoginViewModel model)
{
    if (!ModelState.IsValid)
    {
        return View(model);
    }

    var result = await _signInManager.PasswordSignInAsync(
        model.Email,
        model.Password,
        isPersistent: false,
        lockoutOnFailure: true);

    if (result.Succeeded)
    {
        return RedirectToAction("Index", "Home");
    }

    ModelState.AddModelError(string.Empty,
        "E-posta veya şifre hatalı.");

    return View(model);
}
    }
}
