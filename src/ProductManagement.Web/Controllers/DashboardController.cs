using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagement.Web.Services;

namespace ProductManagement.Web.Controllers;

[Authorize]
public class DashboardController(DashboardService dashboard) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index() => View(await dashboard.GetDashboardAsync());
}
