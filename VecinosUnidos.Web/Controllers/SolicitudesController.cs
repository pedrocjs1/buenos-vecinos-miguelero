using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace VecinosUnidos.Web.Controllers;

public class SolicitudesController : Controller
{
    private readonly IConfiguration _config;

    public SolicitudesController(IConfiguration config)
    {
        _config = config;
    }

    private void SetViewBag()
    {
        ViewBag.ApiBaseUrl = _config["ApiSettings:BaseUrl"];
        ViewBag.GoogleMapsApiKey = _config["ApiSettings:GoogleMapsApiKey"];
    }

    public IActionResult Crear() { SetViewBag(); return View(); }
    public IActionResult Lista() { SetViewBag(); return View(); }
    public IActionResult Mapa() { SetViewBag(); return View(); }
}
