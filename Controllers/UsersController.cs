
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using YuraExtra.Data;
using YuraExtra.Models;
using YuraExtra.ViewModels;


namespace YuraExtra.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }
        
        // Listado
        public async Task<IActionResult> Index()
        {
            var usuarios = await _userManager.Users
                .Include(u => u.Departamento)
                .OrderByDescending(x => x.Departamento )
                .ToListAsync();

            return View(usuarios);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Roles = new SelectList(
                    await _roleManager.Roles.ToListAsync(),
                    "Name", "Name"
                );

            ViewBag.Departamentos = new SelectList(
                    await _context.Departamentos.ToListAsync(),
                    "Id",
                    "Nombre"
                );

            return View();
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AgregarRolCesar()
        {
            var usuario = await _userManager
                .FindByEmailAsync("benjamin.ventasmty@yura.co.kr");

            if (usuario == null)
            {
                return Content("Usuario no encontrado");
            }

            if (!await _userManager.IsInRoleAsync(usuario, "Empleado"))
            {
                await _userManager.AddToRoleAsync(usuario, "Empleado");
            }

            return Content("Rol agregado correctamente");
        }


        // POST CREATE
        [HttpPost]
        public async Task<IActionResult> Create(
                CreateUserViewModel model
            )
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = new SelectList(
                    await _roleManager.Roles.ToListAsync(),
                    "Name", "Name"
                );

                ViewBag.Departamentos = new SelectList(
                    await _context.Departamentos.ToListAsync(),
                    "Id", "Nombre"
                );

                return View(model);
            }

            var usuario = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                NombreCompleto = model.NombreCompleto,
                NumeroEmpleado = model.NumeroEmpleado,
                DepartamentoId = model.DepartamentoId
            };

            var resultado = await _userManager.CreateAsync(
                usuario, 
                model.Password
                );

            if (resultado.Succeeded)
            {
                await _userManager.AddToRoleAsync(
                    usuario, 
                    model.Rol
                    );

                return RedirectToAction(nameof(Index));
            }

            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            ViewBag.Roles = new SelectList(
                await _roleManager.Roles.ToListAsync(),
                "Name",
                "Name"
            );

            ViewBag.Departamentos = new SelectList(
                await _context.Departamentos.ToListAsync(),
                "Id",
                "Nombre"
            );


            return View(model);
        }


    }
}
