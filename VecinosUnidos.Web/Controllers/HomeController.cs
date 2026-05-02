using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace VecinosUnidos.Web.Controllers;

public class HomeController : Controller
{
    private readonly IConfiguration _config;

    public HomeController(IConfiguration config)
    {
        _config = config;
    }

    public IActionResult Index() => RedirectToAction(nameof(Dashboard));

    public IActionResult Dashboard()
    {
        ViewBag.ApiBaseUrl = _config["ApiSettings:BaseUrl"];
        return View();
    }

    public IActionResult Error() => View();
}
