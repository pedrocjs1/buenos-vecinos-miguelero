using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace VecinosUnidos.Web.Controllers;

public class AuthController : Controller
{
    private readonly IConfiguration _config;

    public AuthController(IConfiguration config)
    {
        _config = config;
    }

    [HttpGet]
    public IActionResult Login()
    {
        ViewBag.ApiBaseUrl = _config["ApiSettings:BaseUrl"];
        return View();
    }

    [HttpGet]
    public IActionResult Register()
    {
        ViewBag.ApiBaseUrl = _config["ApiSettings:BaseUrl"];
        return View();
    }
}
