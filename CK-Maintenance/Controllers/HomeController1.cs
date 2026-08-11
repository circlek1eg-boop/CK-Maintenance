using Microsoft.AspNetCore.Mvc;

namespace CK_Maintenance.Controllers
{
    public class HomeController1 : BaseController
    {

        public IActionResult Index()
        {
            return View();
        }
    }
}
