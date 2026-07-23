using Microsoft.AspNetCore.Identity;
using YuraExtra.Models;

namespace YuraExtra.Data
{
    public static class DbInitializer
    {
        public static async Task Inicializar(IServiceProvider serviceProvider)
        {
            var roleManager = 
                serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager = 
                serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // ROLES 
            string[] roles = new string[] 
            { 
                "Admin", 
                "Empleado", 
                "GerenteMX", 
                "GerenteKR", 
                "RH" 
            };

            foreach (var rol in roles)
            {
                if(!await roleManager.RoleExistsAsync(rol))
                {
                    await roleManager.CreateAsync(new IdentityRole(rol));
                }
            }

            string correo = "yamil.ramirez@yura.co.kr";

            var admin = await userManager.FindByEmailAsync(correo);

            if(admin == null)
            {
                var usuario = new ApplicationUser
                {
                    UserName = correo,
                    Email = correo,
                    NombreCompleto = "Administrador",
                    NumeroEmpleado = "20222635",
                };

                var resultado = await userManager.CreateAsync(usuario, "Yam2001!");

                if(resultado.Succeeded)
                {
                    await userManager.AddToRoleAsync(usuario, "Admin");
                }
            }
        }
    }
}
