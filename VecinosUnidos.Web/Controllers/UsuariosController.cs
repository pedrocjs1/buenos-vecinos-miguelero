using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace VecinosUnidos.Web.Controllers;

public class UsuariosController : Controller
{
    private readonly IConfiguration _config;

    public UsuariosController(IConfiguration config)
    {
        _config = config;
    }

    public IActionResult Perfil()
    {
        ViewBag.ApiBaseUrl = _config["ApiSettings:BaseUrl"];
        return View();
    }
}
