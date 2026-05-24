using Microsoft.AspNetCore.Mvc;
using MyMvcApp.Models;

namespace MyMvcApp.Controllers;

public class AccountController : Controller
{
    private static readonly string[] AdminNames = ["Admin", "admin@gmail.com"];
    private const string AdminPassword = "Admin@1234";
    public const string AdminSessionKey = "LoggedInAdmin";

    public IActionResult Login()
    {
        if (IsLoggedIn())
        {
            return RedirectToAction("Index", "Courses");
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (IsValidAdminLogin(model))
        {
            HttpContext.Session.SetString(AdminSessionKey, model.AdminName.Trim());
            return RedirectToAction("Index", "Courses");
        }

        ModelState.AddModelError(string.Empty, "Invalid admin name or password.");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Remove(AdminSessionKey);
        return RedirectToAction(nameof(Login));
    }

    private bool IsLoggedIn()
    {
        return HttpContext.Session.GetString(AdminSessionKey) is not null;
    }

    private static bool IsValidAdminLogin(LoginViewModel model)
    {
        return AdminNames.Any(adminName =>
                string.Equals(model.AdminName.Trim(), adminName, StringComparison.OrdinalIgnoreCase)) &&
            string.Equals(model.Password.Trim(), AdminPassword, StringComparison.OrdinalIgnoreCase);
    }
}
