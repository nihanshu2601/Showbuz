using Microsoft.AspNetCore.Mvc;
using showbudz.Data;

namespace showbudz.Controllers;

public class AuthController : Controller
{
    [HttpPost]
    public IActionResult Login(string email, string password, string returnUrl = "/")
    {
        var user = UserData.Login(email, password);
        if (user == null)
            return Json(new { success = false, message = "Invalid email or password." });

        HttpContext.Session.SetString("UserName", user.Name);
        HttpContext.Session.SetString("UserEmail", user.Email);
        HttpContext.Session.SetInt32("UserId", user.Id);
        return Json(new { success = true, name = user.Name });
    }

    [HttpPost]
    public IActionResult Register(string name, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return Json(new { success = false, message = "All fields are required." });

        if (UserData.FindByEmail(email) != null)
            return Json(new { success = false, message = "An account with this email already exists." });

        var user = UserData.Register(name, email, password);
        HttpContext.Session.SetString("UserName", user.Name);
        HttpContext.Session.SetString("UserEmail", user.Email);
        HttpContext.Session.SetInt32("UserId", user.Id);
        return Json(new { success = true, name = user.Name });
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return Json(new { success = true });
    }

    public IActionResult Status()
    {
        var name = HttpContext.Session.GetString("UserName");
        if (name == null)
            return Json(new { loggedIn = false });
        return Json(new { loggedIn = true, name });
    }
}
