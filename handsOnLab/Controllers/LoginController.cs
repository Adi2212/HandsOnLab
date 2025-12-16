using handsOnLab.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace handsOnLab.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult SignIn()
        {
            ViewBag.Title = "Sign In";
            ViewBag.UserName ="admin";
            return View();
        }

        [HttpPost]
        public IActionResult SignIn(LoginUser user)
        {
            if (ModelState.IsValid)
            {
                if (user.UserName == "test" && user.Password == "test")
                {
                    HttpContext.Session.SetString("UserName", user.UserName);
                    return Redirect("/Home/Index");
                }
                else
                {
                    ViewBag.Message = "Invalide credential";
                    return View(user);
                }
            }
            else
            {
                return View(user);
            }
        }

        public IActionResult SignOut()
        {
            HttpContext.Session?.Clear();
            return Redirect("/Login/SignIn");
        }
    }
}
