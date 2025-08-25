using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BillsSystem.Models;

namespace BillsSystem.Controllers;

public class HomeController : Controller
{

    public IActionResult Index()
    {
        return View();
    }


}
