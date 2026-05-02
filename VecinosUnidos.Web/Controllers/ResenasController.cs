using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace VecinosUnidos.Web.Controllers;

public class ResenasController : Controller
{
    private readonly IConfiguration _config;

    public ResenasController(IConfiguration config)
    {
        _config = config;
    }

    public IActionResult Crear(int? solicitudId, int? destinatarioId)
    {
        ViewBag.ApiBaseUrl = _config["ApiSettings:BaseUrl"];
        ViewBag.SolicitudId = solicitudId;
        ViewBag.DestinatarioId = destinatarioId;
        return View();
    }
}
