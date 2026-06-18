using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using HelpDeskMvc.Models;

namespace HelpDeskMvc.Controllers;

public class HomeController : Controller
{
    private static List<Usuario> usuarios = new List<Usuario>();
    public IActionResult Index()
    {
        return View();
    }
     public IActionResult Cadastro()
    {
        return View();
    }

      public IActionResult Verificacao()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
