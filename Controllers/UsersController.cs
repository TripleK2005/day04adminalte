using Microsoft.AspNetCore.Mvc;

namespace Lab04ADMIN.Controllers
{
    public class UsersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }
    }
}
