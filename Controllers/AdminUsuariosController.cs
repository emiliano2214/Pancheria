using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pancheria.Data;
using Pancheria.Models;     // Usuario, Rol
using Pancheria.Utils;      // RolesCatalog

namespace Pancheria.Controllers
{
    [Authorize(Roles = RolesCatalog.Admin)]
    [Route("Admin/Usuarios")]
    public class AdminUsuariosController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        private readonly UserManager<Usuario> _userManager;
        private readonly RoleManager<Rol> _roleManager;

        public AdminUsuariosController(
            ApplicationDbContext ctx,
            UserManager<Usuario> userManager,
            RoleManager<Rol> roleManager)
        {
            _ctx = ctx;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: /Admin/Usuarios
        [HttpGet("", Name = "AdminUsuarios_Index")]
        public async Task<IActionResult> Index()
        {
            var users = await _ctx.Users.AsNoTracking().ToListAsync();

            var list = new List<UserWithRolesVM>();
            foreach (var u in users)
            {
                var roleNames = await _userManager.GetRolesAsync(u);
                list.Add(new UserWithRolesVM
                {
                    Id = u.Id,
                    Email = u.Email ?? u.UserName,
                    UserName = u.UserName,
                    Roles = roleNames.ToList()
                });
            }
            return View(list);
        }

        // GET: /Admin/Usuarios/SinRol
        [HttpGet("SinRol", Name = "AdminUsuarios_SinRol")]
        public async Task<IActionResult> SinRol()
        {
            var usersSinRol = await _ctx.Users
                .Where(u => !_ctx.UserRoles.Any(ur => ur.UserId == u.Id))
                .AsNoTracking()
                .ToListAsync();

            return View(usersSinRol);
        }

        // GET: /Admin/Usuarios/Editar/{id}
        [HttpGet("Editar/{id}", Name = "AdminUsuarios_Editar_Get")]
        public async Task<IActionResult> Editar(string id)
        {
            var u = await _userManager.FindByIdAsync(id);
            if (u == null) return NotFound();

            var currentRoles = await _userManager.GetRolesAsync(u);

            // ✅ FILTRAR CON LISTA DE NOMBRES PERMITIDOS (NORMALIZADOS) → EF lo traduce a IN(...)
            var allowed = RolesCatalog.DescriptionByName.Keys
                .Select(k => k.ToUpperInvariant())
                .ToList();

            var rolesPermitidos = await _roleManager.Roles
                .AsNoTracking()
                .Where(r => allowed.Contains(r.NormalizedName))
                .OrderBy(r => r.Name)
                .ToListAsync();

            var vm = new EditUserRoleVM
            {
                UserId = u.Id,
                Email = u.Email ?? u.UserName,
                CurrentRoles = currentRoles.ToList(),
                SelectedRole = currentRoles.FirstOrDefault()
            };

            ViewData["Roles"] = rolesPermitidos
                .Select(r => new SelectListItem(
                    text: $"{r.Name} — {(!string.IsNullOrWhiteSpace(r.descripcion) ? r.descripcion : RolesCatalog.GetDescription(r.Name))}",
                    value: r.Name,
                    selected: r.Name.Equals(vm.SelectedRole, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            return View(vm);
        }

        // POST: /Admin/Usuarios/Asignar
        [HttpPost("Asignar", Name = "AdminUsuarios_Asignar_Post")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Asignar(EditUserRoleVM vm)
        {
            var u = await _userManager.FindByIdAsync(vm.UserId);
            if (u == null) return NotFound();

            ModelState.Remove(nameof(EditUserRoleVM.CurrentRoles));

            if (string.IsNullOrWhiteSpace(vm.SelectedRole))
                ModelState.AddModelError(nameof(vm.SelectedRole), "Debes seleccionar un rol.");
            else if (!RolesCatalog.IsAllowed(vm.SelectedRole))
                ModelState.AddModelError(nameof(vm.SelectedRole), $"Rol no permitido: {vm.SelectedRole}");
            else if (!await _roleManager.RoleExistsAsync(vm.SelectedRole))
                ModelState.AddModelError(nameof(vm.SelectedRole), $"El rol '{vm.SelectedRole}' no existe en la base.");

            if (!ModelState.IsValid)
            {
                // ✅ MISMO FILTRO QUE ARRIBA (traducible a SQL)
                var allowed = RolesCatalog.DescriptionByName.Keys
                    .Select(k => k.ToUpperInvariant())
                    .ToList();

                var rolesPermitidos = await _roleManager.Roles
                    .AsNoTracking()
                    .Where(r => allowed.Contains(r.NormalizedName))
                    .OrderBy(r => r.Name)
                    .ToListAsync();

                ViewData["Roles"] = rolesPermitidos.Select(r => new SelectListItem(
                    text: $"{r.Name} — {(!string.IsNullOrWhiteSpace(r.descripcion) ? r.descripcion : RolesCatalog.GetDescription(r.Name))}",
                    value: r.Name,
                    selected: r.Name.Equals(vm.SelectedRole, StringComparison.OrdinalIgnoreCase)));

                return View("Editar", vm);
            }

            // Remover roles actuales
            var actuales = await _userManager.GetRolesAsync(u);
            if (actuales.Count > 0)
            {
                var remove = await _userManager.RemoveFromRolesAsync(u, actuales);
                if (!remove.Succeeded)
                {
                    foreach (var e in remove.Errors) ModelState.AddModelError("", e.Description);
                    return RedirectToRoute("AdminUsuarios_Editar_Get", new { id = vm.UserId });
                }
            }

            // Agregar el seleccionado
            var add = await _userManager.AddToRoleAsync(u, vm.SelectedRole!);
            if (!add.Succeeded)
            {
                foreach (var e in add.Errors) ModelState.AddModelError("", e.Description);
                return RedirectToRoute("AdminUsuarios_Editar_Get", new { id = vm.UserId });
            }

            TempData["Ok"] = $"Rol asignado a {u.Email ?? u.UserName}: {vm.SelectedRole}";
            return RedirectToRoute("AdminUsuarios_Index");
        }
    }

    // --------- ViewModels ----------
    public class UserWithRolesVM
    {
        public string Id { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public List<string> Roles { get; set; } = new();
    }

    public class EditUserRoleVM
    {
        [Required] public string UserId { get; set; } = string.Empty;
        public string? Email { get; set; }
        public List<string> CurrentRoles { get; set; } = new();
        [Display(Name = "Rol a asignar")] public string? SelectedRole { get; set; }
    }
}
