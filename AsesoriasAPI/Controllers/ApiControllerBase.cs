using Microsoft.AspNetCore.Mvc;

namespace AsesoriasAPI.Controllers
{
    public class ApiControllerBase : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
