using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Pancheria.Models;
using Pancheria.Utils;

namespace Pancheria.Data
{
    public static class SeedData
    {
        public static async Task EnsureSeededAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<Rol>>();
            var userManager = services.GetRequiredService<UserManager<Usuario>>();
            var config = services.GetRequiredService<IConfiguration>();

            // ←— ÚNICOS roles válidos
            var roles = RolesCatalog.DescriptionByName.Keys.ToArray();

            // 1) Crear/actualizar roles con su descripción oficial
            foreach (var roleName in roles)
            {
                var desc = RolesCatalog.GetDescription(roleName);
                var existing = await roleManager.FindByNameAsync(roleName);

                if (existing == null)
                {
                    var create = await roleManager.CreateAsync(new Rol
                    {
                        Name = roleName,
                        NormalizedName = roleName.ToUpperInvariant(),
                        descripcion = desc
                    });
                    if (!create.Succeeded)
                        throw new Exception($"No se pudo crear el rol {roleName}: " +
                            string.Join(" | ", create.Errors.Select(e => $"{e.Code}:{e.Description}")));
                }
                else
                {
                    // Si difiere la descripción, la alineamos
                    if (existing.descripcion != desc)
                    {
                        existing.descripcion = desc;
                        var update = await roleManager.UpdateAsync(existing);
                        if (!update.Succeeded)
                            throw new Exception($"No se pudo actualizar el rol {roleName}: " +
                                string.Join(" | ", update.Errors.Select(e => $"{e.Code}:{e.Description}")));
                    }
                }
            }

            // 2) Admin por config (opcional)
            var adminUserName = config["Seed:Admin:UserName"] ?? "admin@pancheria.local";
            var adminEmail = config["Seed:Admin:Email"] ?? adminUserName;
            var adminPassword = config["Seed:Admin:Password"] ?? "Admin.123!";
            var forceRecreate = bool.TryParse(config["Seed:Admin:ForceRecreate"], out var v) && v;

            var adminExisting = await userManager.Users
                .FirstOrDefaultAsync(u => u.NormalizedUserName == adminUserName.ToUpperInvariant());

            if (adminExisting == null)
            {
                var admin = new Usuario
                {
                    UserName = adminUserName,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var createUser = await userManager.CreateAsync(admin, adminPassword);
                if (!createUser.Succeeded)
                    throw new Exception("No se pudo crear el usuario admin: " +
                        string.Join(" | ", createUser.Errors.Select(e => $"{e.Code}:{e.Description}")));

                var addRole = await userManager.AddToRoleAsync(admin, RolesCatalog.Admin);
                if (!addRole.Succeeded)
                    throw new Exception("No se pudo asignar rol Admin: " +
                        string.Join(" | ", addRole.Errors.Select(e => $"{e.Code}:{e.Description}")));
            }
            else if (!await userManager.IsInRoleAsync(adminExisting, RolesCatalog.Admin))
            {
                if (forceRecreate)
                {
                    var del = await userManager.DeleteAsync(adminExisting);
                    if (!del.Succeeded)
                        throw new Exception("No se pudo borrar el usuario existente: " +
                            string.Join(" | ", del.Errors.Select(e => $"{e.Code}:{e.Description}")));

                    var admin = new Usuario
                    {
                        UserName = adminUserName,
                        Email = adminEmail,
                        EmailConfirmed = true
                    };
                    var createUser = await userManager.CreateAsync(admin, adminPassword);
                    if (!createUser.Succeeded)
                        throw new Exception("No se pudo recrear el admin: " +
                            string.Join(" | ", createUser.Errors.Select(e => $"{e.Code}:{e.Description}")));

                    var addRole = await userManager.AddToRoleAsync(admin, RolesCatalog.Admin);
                    if (!addRole.Succeeded)
                        throw new Exception("No se pudo asignar rol Admin: " +
                            string.Join(" | ", addRole.Errors.Select(e => $"{e.Code}:{e.Description}")));
                }
                else
                {
                    var addRole = await userManager.AddToRoleAsync(adminExisting, RolesCatalog.Admin);
                    if (!addRole.Succeeded)
                        throw new Exception("No se pudo asignar rol Admin: " +
                            string.Join(" | ", addRole.Errors.Select(e => $"{e.Code}:{e.Description}")));
                }
            }
        }
    }
}
