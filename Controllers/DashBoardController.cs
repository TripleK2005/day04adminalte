using Microsoft.AspNetCore.Mvc;

namespace Lab04ADMIN.Controllers
{
    public class DashBoardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
