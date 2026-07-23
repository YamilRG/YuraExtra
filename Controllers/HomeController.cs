using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YuraExtra.Models;
using Microsoft.EntityFrameworkCore;
using YuraExtra.Data;
using YuraExtra.ViewModels;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace YuraExtra.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {

        public readonly ApplicationDbContext _context;

        private readonly ILogger<HomeController> _logger;

        private readonly UserManager<ApplicationUser> _userManager;


        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {

            _logger = logger;
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var usuario = await _userManager.GetUserAsync(User);

            bool esAdmin =
                User.IsInRole("Admin");

            bool esRH = User.IsInRole("RH");

            DashboardViewModel model;

            if (esAdmin || esRH)
            {
                model = new DashboardViewModel
                {
                    PendienteMX = await _context.TiempoExtras
                 .CountAsync(x => x.Estado == EstadoTiempoExtra.PendienteMX),

                    PendienteKr = await _context.TiempoExtras
                 .CountAsync(x => x.Estado == EstadoTiempoExtra.PendienteKR),

                    Rechazados = await _context.TiempoExtras
                 .CountAsync(x =>
                     x.Estado == EstadoTiempoExtra.RechazadoMX ||
                     x.Estado == EstadoTiempoExtra.RechazadoKR),

                    TotalRegistros = await _context.TiempoExtras
                 .CountAsync()
                };
            }
            else
            {
                var departamentoId = usuario!.DepartamentoId;

                model = new DashboardViewModel
                {
                    PendienteMX = await _context.TiempoExtras
                        .CountAsync(x =>
                            x.DepartamentoId == departamentoId &&
                            x.Estado == EstadoTiempoExtra.PendienteMX),

                    PendienteKr = await _context.TiempoExtras
                        .CountAsync(x =>
                            x.DepartamentoId == departamentoId &&
                            x.Estado == EstadoTiempoExtra.PendienteKR),

                    Rechazados = await _context.TiempoExtras
                        .CountAsync(x =>
                            x.DepartamentoId == departamentoId &&
                            (
                                x.Estado == EstadoTiempoExtra.RechazadoMX ||
                                x.Estado == EstadoTiempoExtra.RechazadoKR
                            )),

                    TotalRegistros = await _context.TiempoExtras
                        .CountAsync(x =>
                            x.DepartamentoId == departamentoId)
                };
            }

                return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
