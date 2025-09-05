using Microsoft.AspNetCore.Mvc;

namespace ASP.NET_Core_MVC_A02.Controllers
{
    public class AccountsController : Controller
    {
        public IActionResult Login()    
        {
            return View();
        }
    }
}
