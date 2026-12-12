using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SifaPati.Controllers;

[Authorize(Roles = "Admin")]
public class YonetimPaneliController : Controller
{
    [HttpGet]
    public IActionResult Index() => View();
}
