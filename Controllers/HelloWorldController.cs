using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;

namespace MvcMovie.Controllers;

public class HelloWorldController : Controller
{
    //
    // GET: /HellowWorld/
    public IActionResult Index()
    {
        return View();
    }
    //
    // GET: /HellowWorld/Welcome/
    // Requires using System.Text.Encodings.Web;
    public IActionResult Welcome(string name, int numTimes = 1)
    {
        ViewData["Message"] = "Thank you for testing the MVC .NET approach " + name + "!";
        ViewData["NumTimes"] = numTimes;
        return View();
}
}