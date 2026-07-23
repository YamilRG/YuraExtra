using Microsoft.AspNetCore.Mvc;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using YuraExtra.Data;
using YuraExtra.Models;
using Azure.Identity;
using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.Validation;


namespace YuraExtra.Controllers
{
    [Authorize (Roles = "Empleado")]
    public class TiempoExtraController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TiempoExtraController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;

            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult SubirExcel()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SubirExcel(IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
            {
                TempData["Error"] = "Seleccione un archivo Excel válido.";
                return View();
            }

            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                TempData["Error"] = "Usuario no encontrado.";
                return View();
            }

            if (!usuario.DepartamentoId.HasValue)
            {
                TempData["Error"] = "El usuario no tiene un departamento asignado.";
                return View();
            }

            using var stream = new MemoryStream();

            await archivo.CopyToAsync(stream); 
            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheet(1);

            int ultimaFila = worksheet.LastRowUsed().RowNumber();

            int registrosProcesados = 0;

            var departamentos = await _context.Departamentos.ToListAsync();

            var lote = new LoteTiempoExtra
            {
                FechaCarga = DateTime.Now,
                UsuarioCargaId = usuario.Id,
                DepartamentoId = usuario.DepartamentoId.Value,
                Estado = EstadoTiempoExtra.PendienteMX
            };

            _context.LotesTiempoExtra.Add(lote);
            await _context.SaveChangesAsync();

            for (int filaActual = 6; filaActual <= ultimaFila; filaActual++)
            {
                var fila = worksheet.Row(filaActual);

                if(string.IsNullOrWhiteSpace(fila.Cell(1).GetString()))
                {
                    continue;
                }
                try
                {
                    DateTime fecha;
                    if(!DateTime.TryParse(
                            fila.Cell(3).GetString(), out fecha))
                    {
                        fecha = fila.Cell(3).GetDateTime();
                    }
                    decimal horas = 
                        Convert.ToDecimal(fila.Cell(4).GetString());
                    int estado = 0; // PendienteMX

                    var nombreDepartamentoEmpleado =
                            fila.Cell(6).GetString().Trim();

                    var departamentoEmpleado = departamentos.FirstOrDefault(x => 
                        x.Nombre.Trim().ToUpper() ==
                        nombreDepartamentoEmpleado.Trim().ToUpper());

                    if (departamentoEmpleado == null)
                    {
                        TempData["Error"] =
                            $"Departamento no encontrado: {nombreDepartamentoEmpleado}";

                        continue;
                    }

                    var tiempoExtra = new TiempoExtra
                    {
                        NumeroEmpleado = fila.Cell(1).GetString(),
                        NombreEmpleado = fila.Cell(2).GetString(),
                        Fecha = fecha,
                        Horas = horas,
                        Planta = fila.Cell(5).GetString(),

                        // Departamento que aprueba
                        DepartamentoId = usuario.DepartamentoId.Value,

                        // Departamento real del empleado
                        DepartamentoEmpleadoId = departamentoEmpleado.Id,

                        Area = fila.Cell(7).GetString(),
                        SubArea = fila.Cell(8).GetString(),
                        Clasificacion = fila.Cell(9).GetString(),
                        Turno = fila.Cell(10).GetString(),

                        Estado = EstadoTiempoExtra.PendienteMX,

                        UsuarioCargaId = usuario.Id,

                        LoteTiempoExtraId = lote.Id,
                    };

                    _context.TiempoExtras.Add(tiempoExtra);
                    registrosProcesados++;

                } catch
                {
                    TempData["Error"] = $"Error al procesar la fila {filaActual}. Asegúrese de que los datos sean correctos.";
                }
            }


            await _context.SaveChangesAsync();

            TempData["Success"] = $"Archivo procesado correctamente; {registrosProcesados} registros agregados.";


            return RedirectToAction(nameof(SubirExcel));
        }

        [HttpGet]
        public async Task<IActionResult> MisArchivos()
        {
            var usuario = await _userManager.GetUserAsync(User);

            var lotes = await _context.LotesTiempoExtra
                .Include(x => x.Departamento)
                .Where(x => x.UsuarioCargaId == usuario!.Id)
                .Select(x => new MisArchivosViewModel
                {
                    Id = x.Id,

                    FechaCarga = x.FechaCarga,

                    Estado = x.Estado,

                    Departamento = x.Departamento!.Nombre,

                    TotalRegistros = _context.TiempoExtras
                        .Count(t => t.LoteTiempoExtraId == x.Id),

                    TotalEmpleados = _context.TiempoExtras
                        .Where(t => t.LoteTiempoExtraId == x.Id)
                        .Select(t => t.NumeroEmpleado)
                        .Distinct()
                        .Count(),

                    TotalHoras = _context.TiempoExtras
                        .Where(t => t.LoteTiempoExtraId == x.Id)
                        .Sum(t => t.Horas)
                })
                .OrderByDescending(x => x.FechaCarga)
                .ToListAsync();


            return View(lotes);
        }

        [HttpPost]
        public async Task<IActionResult> EliminarLote(int id)
        {
            var usuario = await _userManager.GetUserAsync(User);

            var lote = await _context.LotesTiempoExtra
                .FirstOrDefaultAsync(x => x.Id == id && x.UsuarioCargaId == usuario!.Id);

            if (lote == null)
            {
                return NotFound();
            }
            if(lote.Estado != EstadoTiempoExtra.PendienteMX)
            {
                TempData["Error"] = "Este lote ya inicio el proceso de aprobacion y no puede eliminarse. ";
                return RedirectToAction(nameof(MisArchivos));
            }

            var registros = await _context.TiempoExtras
                .Where(x => x.LoteTiempoExtraId == id)
                .ToListAsync();

            _context.TiempoExtras.RemoveRange(registros);

            _context.LotesTiempoExtra.Remove(lote);

            await _context.SaveChangesAsync();

            TempData["Success"] = "El lote y sus registros fueron eliminados correctamente";

            return RedirectToAction(nameof(MisArchivos));

        }


    }
}
