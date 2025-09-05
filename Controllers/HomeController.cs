using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace ASP.NET_Core_MVC_A02.Controllers
{
    public class HomeController : Controller
    {
        //[HttpGet]
        //public string Index()
        //{
        //    return $"Hello Tamer :)";
        //}

        //public string Index(int id, string name)
        //{
        //    return $"Hello Tamer :) Id = {id}, Name = {name}";
        //}

        //public ContentResult Index()
        //{
        //    var res = new ContentResult
        //    {
        //        StatusCode = StatusCodes.Status200OK,
        //        Content = $"Hello Tamer from index!  :)  ",
        //        ContentType = "text/html" // "applicaton/json" , "object/pdf"
        //    };
        //    return res;
        //}

        //public RedirectResult Redirect()
        //{
        //    var res = new RedirectResult("https://www.google.com");
        //    return res;
        //}

        //public RedirectToActionResult Redirect2()
        //{
        //    var res = new RedirectToActionResult(nameof(HomeController.Index), "Home", new { });
        //    return res;
        //}

        //public IActionResult Redirect()
        //{
        //    return RedirectToAction("Index", "", new { });
        //}


        // ------------ using IActionResult ------------
        //public IActionResult Index()
        //{
        //    return Content("Hello Tamer!", "text/html"); 
        //}

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Privacy()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ContactUs()
        {
            return View();
        }
        [HttpGet]
        public IActionResult AboutUs()  
        {
            return View();
        }


    }
}
