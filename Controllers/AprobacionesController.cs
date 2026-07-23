using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using YuraExtra.Data;
using YuraExtra.Models;
using YuraExtra.ViewModels;
using ClosedXML.Excel;
using System.Runtime.InteropServices;

namespace YuraExtra.Controllers
{
    [Authorize]
    public class AprobacionesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AprobacionesController(
                ApplicationDbContext context,
                UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }


        //--------------------------------------------------------------
        // FLUJO PENDIENTES | GERENTE MX
        //--------------------------------------------------------------
        [Authorize(Roles = "RH, Admin, GerenteMX")]
        public async Task<IActionResult> PendientesMX()
        {
            var usuario = await _userManager.GetUserAsync(User);

            var registros = await _context.TiempoExtras
                .Include(x => x.Departamento)
                .Include(x => x.DepartamentoEmpleado)
                .Where(x =>
                    x.DepartamentoId == usuario!.DepartamentoId &&
                    x.Estado == EstadoTiempoExtra.PendienteMX)
                .OrderByDescending(x => x.Fecha)
                .ToListAsync();

            return View(registros);
        }

        //--------------------------------------------------------------
        // FLUJO PAR APROBAR TIEMPO EXTRA | GERENTE MX
        //--------------------------------------------------------------
        [Authorize(Roles = "RH, Admin, GerenteMX")]
        public async Task<IActionResult> AprobarMX(int id)
        {
            var registro = await _context.TiempoExtras.FindAsync(id);
            var gerente = await _userManager.GetUserAsync(User);

            if (registro == null)
            {
                return NotFound();
            }

            registro.Estado
                = EstadoTiempoExtra.PendienteKR;

            registro.FechaAprobacionMX
                = DateTime.Now;

            registro.GerenteMXId = gerente!.Id;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PendientesMX));
        }

        //--------------------------------------------------------------
        // FLUJO PAR VISTA DETALLES TIEMPO EXTRA | GERENTE MX
        //--------------------------------------------------------------

        [Authorize(Roles = "RH, Admin, GerenteMX, Empleado")]
        public async Task<IActionResult> DetalleMX(int id)
        {
            var usuario = await _userManager.GetUserAsync(User);

            var registro = await _context.TiempoExtras
                .Include(x => x.Departamento)
                .Include(x => x.DepartamentoEmpleado)
                .Include(x => x.UsuarioCarga)
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.DepartamentoId == usuario!.DepartamentoId);

            if (registro == null)
            {
                return NotFound();
            }

            return View(registro);
        }

        /* [Authorize(Roles = "RH, Admin, GerenteMX, GerenteKR, Empleado")]
         public async Task<IActionResult> DetalleSoliciutd(int id)
         {
             var usuario = await _userManager.GetUserAsync(User);

             var registro = await
         } */

        //--------------------------------------------------------------
        // FLUJO PAR VISTA RECHAZO TIEMPO EXTRA | GERENTE MX
        //--------------------------------------------------------------
        [Authorize(Roles = "Admin, RH, GerenteMX, GerenteKR, Empleado")]
        public async Task<IActionResult> Rechazados()
        {
            var usuario = await _userManager.GetUserAsync(User);

            bool esAdmin = User.IsInRole("Admin");
            bool esRH = User.IsInRole("RH");

            IQueryable<TiempoExtra> query = _context.TiempoExtras
                .Include(x => x.Departamento)
                .Include(x => x.DepartamentoEmpleado)
                .Include(x => x.UsuarioCarga)
                .Where(x =>
                    x.Estado == EstadoTiempoExtra.RechazadoMX ||
                    x.Estado == EstadoTiempoExtra.RechazadoKR
                );

            if (!esAdmin && !esRH)
            {
                query = query.Where(x =>
                    x.DepartamentoId == usuario!.DepartamentoId);

            }

            var registros = await query.OrderByDescending
                (x => x.FechaRegistro).ToListAsync();

            return View(registros);
        }
        //--------------------------------------------------------------
        // FLUJO PARA VISTA RECHAZO TIEMPO EXTRA | GERENTE MX
        //--------------------------------------------------------------
        [HttpGet]
        [Authorize(Roles = "RH, Admin, GerenteMX")]
        public IActionResult RechazarMX(int id)
        {
            var model = new RechazoViewModel
            {
                Id = id
            };

            return View(model);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "RH, Admin, GerenteMX")]
        public async Task<IActionResult> RechazarMX(
    RechazoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var registro = await _context.TiempoExtras.FindAsync(model.Id);

            if (registro == null)
            {
                return NotFound();
            }

            registro.Estado = EstadoTiempoExtra.RechazadoMX;

            registro.ComentarioRechazo = model.Motivo;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PendientesMX));
        }

        //--------------------------------------------------------------
        // FLUJO PAR VISTA DETALLES TIEMPO EXTRA | GERENTE COREANO
        //--------------------------------------------------------------
        [Authorize(Roles = "RH, Admin, GerenteKR")]
        public async Task<IActionResult> DetalleKR(int id)
        {
            var usuario = await _userManager.GetUserAsync(User);

            var registros = await _context.TiempoExtras
                .Include(x => x.Departamento)
                .Include(x => x.DepartamentoEmpleado)
                .Include(x => x.UsuarioCarga)
                .FirstOrDefaultAsync(x =>
                    x.Id == id &&
                    x.DepartamentoId == usuario!.DepartamentoId);

            if (registros == null)
            {
                return NotFound();
            }

            return View(registros);

        }

        //------------------------------------------------------
        // FLUJO DE SISTEMA DE LOTES PARA APROBAR GERENTE COREANO
        //------------------------------------------------------

        // COMPROBRACIONES DE GERENTE COREANO

        [Authorize(Roles = "RH, Admin, GerenteKR")]
        public async Task<IActionResult> PendientesKR()
        {
            var usuario = await _userManager.GetUserAsync(User);
            var resumenes = await _context.TiempoExtras
                .Include(x => x.LoteTiempoExtra)
                .Include(x => x.UsuarioCarga)
                .Include(x => x.GerenteMX)
                .Where(x =>
                    x.DepartamentoId == usuario!.DepartamentoId &&
                    x.Estado == EstadoTiempoExtra.PendienteKR)
                .GroupBy(x => x.LoteTiempoExtraId)
                .Select(g => new ResumenLoteKRViewModel
                {
                    LoteId = g.Key ?? 0,

                    FechaCarga = g.FirstOrDefault().LoteTiempoExtra!.FechaCarga,

                    UsuarioCarga = g.First().UsuarioCarga!.NombreCompleto,

                    GerenteMX =
                        g.First().GerenteMX != null
                            ? g.First().GerenteMX.NombreCompleto
                            : "Sin aprobar MX",

                    Departamento = g.First().Departamento!.Nombre,

                    TotalEmpleados = g.Count(),

                    TotalHoras = g.Sum(x => x.Horas),
                })
                .OrderByDescending(x => x.FechaCarga)
                .ToListAsync();

            return View(resumenes);
        }

       
        // DETALLES KR PARA APROBAR LOTE

        [Authorize(Roles = "GerenteKR, RH")]
        public async Task<IActionResult> DetalleLoteKR(int id)
        {
            var registros = await _context.TiempoExtras
                .Include(x => x.DepartamentoEmpleado)
                .Include(x => x.LoteTiempoExtra)
                .Where(x => x.LoteTiempoExtraId == id)
                .OrderBy(x => x.NombreEmpleado)
                .ToListAsync();

            if (!registros.Any())
            {
                return NotFound();
            }

            return View(registros);
        }

        [Authorize(Roles = "GerenteKR, RH")]
        public async Task<IActionResult> AprobarLoteKR(int id)
        {
            var gerente = await _userManager.GetUserAsync(User);

            var registros = await _context.TiempoExtras
                .Where(x =>
                    x.LoteTiempoExtraId == id &&
                    x.Estado == EstadoTiempoExtra.PendienteKR)
                .ToListAsync();

            if (!registros.Any())
            {
                return NotFound();
            }

            foreach (var registro in registros)
            {
                registro.GerenteKRId = gerente!.Id;
                registro.Estado = EstadoTiempoExtra.AprobadoKR;

                registro.FechaAprobacionKR = DateTime.Now;
                
            }

            var lote = await _context.LotesTiempoExtra
                .FirstOrDefaultAsync(x => x.Id == id);

            if (lote != null)
            {
                lote.Estado = EstadoTiempoExtra.AprobadoKR;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = 
                $"Se Aprobaron {registros.Count} registros correctamente.";

            return RedirectToAction(nameof(PendientesKR));

        }

        [Authorize(Roles = "GerenteKR")]
        public IActionResult RechazarLoteKR(int id)
        {
            var model = new RechazoViewModel
            {
                Id = id
            };

            return View(model);
        }

        [HttpPost]
        [Authorize(Roles = "GerenteKR")]
        public async Task<IActionResult> RechazarLoteKR(RechazoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);

            }

            var registros = await _context.TiempoExtras
                .Where(x =>
                    x.LoteTiempoExtraId == model.Id &&
                    x.Estado == EstadoTiempoExtra.PendienteKR)
                .ToListAsync();

            if (!registros.Any())
            {
                return NotFound();
            }

            foreach(var registro in registros)
            {
                registro.Estado = EstadoTiempoExtra.RechazadoKR;
                registro.ComentarioRechazo = model.Motivo;

            }

            var lote = await _context.LotesTiempoExtra
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (lote != null)
            {
                lote.Estado = EstadoTiempoExtra.RechazadoKR;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] =
                $"Se rechazó el lote completo {registros.Count} registros";

            return RedirectToAction(nameof(PendientesKR));
        }




        //--------------------------------------------------------------
        // FIN DE FLUJO DE SISTEMA DE LOTES PARA APROBAR GERENTE COREANO
        //--------------------------------------------------------------


        //--------------------------------------------------------------
        // FLUJO DE APROBACION | RECHAZO | EDICION DE REGISTROS COREANOS
        //--------------------------------------------------------------

        [Authorize(Roles = "RH, GerenteKR")]
        public async Task<IActionResult> AprobarKR(int id)
        {
            var registro = await _context.TiempoExtras.FindAsync(id);

            if (registro == null)
            {
                return NotFound();
            }

            registro
                .Estado = EstadoTiempoExtra.AprobadoKR;

            registro
                .FechaAprobacionKR = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PendientesKR));
        }

        [HttpGet]
        [Authorize(Roles = "RH, GerenteKR")]
        public async Task<IActionResult> RechazarKR(int id)
        {
            var model = new RechazoViewModel
            {
                Id = id
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "RH, GerenteKR")]
        public async Task<IActionResult> RechazarKR(RechazoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var registro = await _context.TiempoExtras
                .FindAsync(model.Id);

            if(registro == null)
            {
                return NotFound();
            }

            registro.Estado =
                EstadoTiempoExtra.RechazadoKR;

            registro.ComentarioRechazo = 
                model.Motivo;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PendientesKR));

        }

        //--------------------------------------------------------------
        // FIN FLUJO DE APROBACION | RECHAZO | EDICION DE REGISTROS COREANOS
        //--------------------------------------------------------------

        //--------------------------------------------------------------
        // FLUJO DE REGISTROS APROBADOS COMPLETAMENES | RECURSO HUMANOS
        //--------------------------------------------------------------

        // FASE FINAL RH - RECURSOS HUMANOS
        [Authorize(Roles = "RH, Admin")]
        public async Task<IActionResult> Aprobados(
            DateTime? fechaInicio,
            DateTime? fechafin,
            int? departamentoId)
        {
            var query = _context.TiempoExtras
                .Include(x => x.Departamento)
                .Include(x => x.UsuarioCarga)
                .Include(x => x.GerenteMX)
                .Include(x => x.GerenteKR)
                .Include(x => x.DepartamentoEmpleado)
                .Where(x => x.Estado == EstadoTiempoExtra.AprobadoKR)
                .AsQueryable();

            if (fechaInicio.HasValue)
            {
                query = query.Where(x => x.Fecha >= fechaInicio.Value);
            }

            if (fechafin.HasValue)
            {
                query = query.Where(x => x.Fecha <= fechafin.Value);
            }

            if (departamentoId.HasValue)
            {
                query = query.Where(x => x.DepartamentoId == departamentoId.Value); 
            }

            var registros = await query
                .OrderByDescending(x => x.Fecha)
                .ToListAsync();

            var model = new AprobadosRHViewModel
            {
                FechaInicio = fechaInicio,
                FechaFin = fechafin,
                DepartamentoId = departamentoId,
                Departamentos = 
                    await _context.Departamentos
                        .OrderBy(x => x.Nombre)
                        .ToListAsync(),
                
                Registros = registros,

                TotalRegistros = registros.Count,

                TotalHoras = registros.Sum(x => x.Horas)

            };

            return View(model);
        }

        [Authorize(Roles = "RH,Admin")]
        public async Task<IActionResult> ExportarExcel(
            DateTime? fechaInicio,
            DateTime? fechaFin,
            int? departamentoId)
        {
            var query = _context.TiempoExtras
                .Include(x => x.Departamento)
                .Include(x => x.DepartamentoEmpleado)
                .Where(x =>
                    x.Estado == EstadoTiempoExtra.AprobadoKR)
                .AsQueryable();

            if (fechaInicio.HasValue)
            {
                query = query.Where(x => x.Fecha >= fechaInicio.Value);
            }

            if(fechaFin.HasValue)
            {
                query = query.Where(x => x.Fecha <= fechaFin.Value);
            }

            if (departamentoId.HasValue)
            {
                query = query.Where(x => x.DepartamentoId == departamentoId.Value);
            }

            var registros = await query
                .OrderBy(x => x.Fecha)
                .ToListAsync();

            using var workbook = new XLWorkbook();

            var ws = workbook.Worksheets.Add("Tiempo Extra");

            ws.Cell(1, 1).Value = "No Empleado";
            ws.Cell(1, 2).Value = "Nombre";
            ws.Cell(1, 3).Value = "Depto Empleado";
            ws.Cell(1, 4).Value = "Depto Aprobador";
            ws.Cell(1, 5).Value = "Fecha";
            ws.Cell(1, 6).Value = "Horas";
            ws.Cell(1, 7).Value = "Area";
            ws.Cell(1, 8).Value = "SubArea";
            ws.Cell(1, 9).Value = "Clasificacion";
            ws.Cell(1, 10).Value = "Turno";

            int fila = 2;

            foreach (var item in registros)
            {
                ws.Cell(fila, 1).Value = item.NumeroEmpleado;
                ws.Cell(fila, 2).Value = item.NombreEmpleado;
                ws.Cell(fila, 3).Value = item.DepartamentoEmpleado?.Nombre;
                ws.Cell(fila, 4).Value = item.Departamento?.Nombre;
                ws.Cell(fila, 5).Value = item.Fecha;
                ws.Cell(fila, 6).Value = item.Horas;
                ws.Cell(fila, 7).Value = item.Area;
                ws.Cell(fila, 8).Value = item.SubArea;
                ws.Cell(fila, 9).Value = item.Clasificacion;
                ws.Cell(fila, 10).Value = item.Turno;

                fila++;
            }

            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            var contenido = stream.ToArray();

            return File(
                    contenido,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        $"TiempoExtra_{DateTime.Now:yyyyMMddHHmmss}.xlsx"
                );
        }

        //--------------------------------------------------------------
        // FLUJO DE REGISTROS APROBADOS COMPLETAMENES | RECURSO HUMANOS
        //--------------------------------------------------------------

        //--------------------------------------------------------------
        // FLUJO DE REGISTROS APROBADOS POR SELECCION | GERENTE MX
        //--------------------------------------------------------------

        [HttpPost]
        public async Task<IActionResult> AprobarSeleccionadosMX(List<int> ids)
        {
            var registros = await _context.TiempoExtras
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();
            var gerente = await _userManager.GetUserAsync(User);

            foreach(var registro in registros)
            {
                registro.Estado = EstadoTiempoExtra.PendienteKR;

                registro.FechaAprobacionMX = DateTime.Now;

                registro.GerenteMXId = gerente!.Id;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PendientesMX));
        }

        [HttpPost]
        [Authorize(Roles = "RH, GerenteMX")]
        public async Task<IActionResult> RechazarSeleccionadosMX(
    List<int> ids)
        {
            if (ids == null || !ids.Any())
            {
                return RedirectToAction(nameof(PendientesMX));
            }

            var registros = await _context.TiempoExtras
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();

            foreach (var registro in registros)
            {
                registro.Estado =
                    EstadoTiempoExtra.RechazadoMX;

                registro.ComentarioRechazo =
                    "Rechazados No Tiempo Extra Autorizado";
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PendientesMX));
        }

        [HttpPost]
        [Authorize(Roles = "RH, GerenteMX")]
        public async Task<IActionResult> AprobarTodoMX()
        {
            var usuario = await _userManager.GetUserAsync(User);

            var registros = await _context.TiempoExtras
                .Where(x => 
                    x.DepartamentoId == 
                        usuario.DepartamentoId
                        &&
                    x.Estado == EstadoTiempoExtra.PendienteMX)
                .ToListAsync();

            foreach(var registro in registros)
            {
                registro.Estado = EstadoTiempoExtra.PendienteKR;

                registro.FechaAprobacionMX = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PendientesMX));
        }

        [HttpPost]
        public async Task<IActionResult> AprobarSeleccionadosKR(List<int> ids)
        {
            var registros = await _context.TiempoExtras
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();

            foreach (var registro in registros)
            {
                registro.Estado = EstadoTiempoExtra.AprobadoKR;

                registro.FechaAprobacionKR = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PendientesKR));
        }
        [HttpPost]
        [Authorize(Roles = "RH, Admin, GerenteKR")]
        public async Task<IActionResult> RechazarSeleccionadosKR(
            List<int> ids)
        {
            if (ids == null || !ids.Any())
            {
                return RedirectToAction(nameof(PendientesKR));
            }

            var registros = await _context.TiempoExtras
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();

            foreach (var registro in registros)
            {
                registro.Estado =
                    EstadoTiempoExtra.RechazadoKR;

                registro.ComentarioRechazo =
                    "Rechazados No Tiempo Extra Autorizado";
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PendientesKR));
        }

        //--------------------------------------------------------------
        // FIN DE FLUJO DE REGISTROS APROBADOS POR SELECCION | GERENTE MX
        //--------------------------------------------------------------

        //--------------------------------------------------------------
        // FIN DE FLUJO DE SOLICITUDES DE EMPLEADO TIEMPO EXTRA | GERENTE MX
        //--------------------------------------------------------------

        [Authorize(Roles = "Empleado")]
        public async Task<IActionResult> MisSolicitudes()
        {
            var usuario = await _userManager.GetUserAsync(User);

            var registros = await _context.TiempoExtras
                .Include(x => x.Departamento)
                .Include(x => x.DepartamentoEmpleado)
                .Where(x =>
                    x.UsuarioCargaId == usuario!.Id)
                .OrderByDescending(x => x.FechaRegistro)
                .ToListAsync();

            ViewBag.PendienteMX = registros.Count(x =>
                x.Estado == EstadoTiempoExtra.PendienteMX);

            ViewBag.PendienteKR = registros.Count(x =>
                x.Estado == EstadoTiempoExtra.PendienteKR);

            ViewBag.Aprobados = registros.Count(x =>
                x.Estado == EstadoTiempoExtra.AprobadoKR);

            ViewBag.Rechazados = registros.Count(x =>
                x.Estado == EstadoTiempoExtra.RechazadoMX ||
                x.Estado == EstadoTiempoExtra.RechazadoKR);

            return View(registros);
        }
    }
}
