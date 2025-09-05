using ASP.NET_Core_MVC_A02.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP.NET_Core_MVC_A02.Controllers;

public class ProductsController : Controller
{
    public IActionResult Get([FromRoute] int id)
    {
        return Content($"Product with id {id}");
    }

    //public IActionResult Create([FromRoute] int id,[FromQuery] string name)
    //{
    //    return Content($"Add Product with id : {id}, Name : {name}");
    //}


    public IActionResult Create(Product product)
    {
        return Content($"Add Product with id : {product.Id}, Name : {product.Name}");
    }


}
