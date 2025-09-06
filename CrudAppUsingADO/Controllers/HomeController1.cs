using Microsoft.AspNetCore.Mvc;

namespace CrudAppUsingADO.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
