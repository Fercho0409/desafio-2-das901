using Microsoft.AspNetCore.Mvc;

namespace ColegioSanJose.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
