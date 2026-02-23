using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RoleBasedWebsite.Controllers
{
    [Authorize(Roles = "User")]
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Message"] = "Welcome User! You have access to user features.";
            return View();
        }

        public IActionResult Dashboard()
        {
            ViewData["Message"] = "User Dashboard - Your personalized area";
            return View();
        }

        public IActionResult Profile()
        {
            ViewData["Message"] = "User Profile";
            return View();
        }
    }
}