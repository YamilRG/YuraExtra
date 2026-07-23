using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YuraExtra.Data;
using YuraExtra.Models;
using YuraExtra.ViewModels; 

namespace YuraExtra.Controllers
{
    [Authorize]
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public ReportesController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }
        // Listado de reportes
        [Authorize(Roles = "GerenteKR, RH")]
        public async Task<IActionResult> HistorialKR(
                DateTime? fechaInicio,
                DateTime? fechaFin
            )
        {
            var usuario = await _userManager.GetUserAsync(User);

            var query = _context.TiempoExtras
                .Include(x => x.Departamento)          // <-- Agregar
                .Include(x => x.DepartamentoEmpleado)
                .Include(x => x.GerenteMX)
                .Include(x => x.GerenteKR)
                .Where(x =>
                    x.Estado == EstadoTiempoExtra.AprobadoKR &&
                    x.DepartamentoId == usuario!.DepartamentoId)
                .AsQueryable();

            if (fechaInicio.HasValue)
            {
                query = query.Where(x => x.Fecha >= fechaInicio.Value);
            }

            if (fechaFin.HasValue)
            {
                query = query.Where(x => x.Fecha <= fechaFin.Value);
            }

            var registros = await query
                .OrderByDescending(x => x.Fecha)
                .ToListAsync();

            var model = new AprobadosRHViewModel
            {
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,

                Registros = registros,

                TotalRegistros = registros.Count,

                TotalHoras = registros.Sum(x => x.Horas)
            };



            return View(model);
        }
        [Authorize(Roles = "GerenteKR,Admin")]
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

            if (fechaFin.HasValue)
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
    }
}
