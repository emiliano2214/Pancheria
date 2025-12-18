using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pancheria.Data;
using Pancheria.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Pancheria.Controllers
{
    [Authorize]
    public class ComprasController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public ComprasController(ApplicationDbContext ctx) => _ctx = ctx;

        // GET: /Compras
        public async Task<IActionResult> Index()
        {
            var data = await _ctx.Compra
                .Include(c => c.Usuario)
                .Include(c => c.CompraIngredientes).ThenInclude(ci => ci.Ingrediente)
                .AsNoTracking()
                .ToListAsync();

            return View(data);
        }

        // GET: /Compras/Detalles/5  y  /Compras/Detalle/5
        [HttpGet("Detalles/{id:int}")]
        [HttpGet("Detalle/{id:int}")]
        public async Task<IActionResult> Detalles(int id)
        {
            var compra = await _ctx.Compra
                .Include(c => c.Usuario)
                .Include(c => c.CompraIngredientes).ThenInclude(ci => ci.Ingrediente)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCompra == id);

            if (compra == null) return NotFound();

            // Tu archivo es Views/Compras/Detalle.cshtml (singular)
            return View("Detalle", compra);
        }

        // GET: /Compras/Crear
        [HttpGet]
        public IActionResult Crear()
        {
            ViewData["UsuarioId"] = new SelectList(
                _ctx.Users.AsNoTracking(),
                "Id",
                "Email"
            );

            ViewData["Ingredientes"] = _ctx.Ingrediente
                .AsNoTracking()
                .OrderBy(i => i.Nombre)
                .ToList();

            return View(new Compra { Fecha = DateTime.Now });
        }

        // POST: /Compras/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(
            Compra m,
            int[] IngredienteSeleccionados,
            Dictionary<string, string> Cantidades)
        {
            // Validar usuario de Identity
            if (string.IsNullOrWhiteSpace(m.UsuarioId) || !await _ctx.Users.AnyAsync(u => u.Id == m.UsuarioId))
                ModelState.AddModelError(nameof(m.UsuarioId), "Usuario inexistente o no seleccionado.");

            if (!ModelState.IsValid)
            {
                ViewData["UsuarioId"] = new SelectList(_ctx.Users.AsNoTracking(), "Id", "Email", m.UsuarioId);
                ViewData["Ingredientes"] = await _ctx.Ingrediente.AsNoTracking().OrderBy(i => i.Nombre).ToListAsync();
                return View(m);
            }

            // 1) Cabecera
            _ctx.Compra.Add(m);
            await _ctx.SaveChangesAsync(); // genera IdCompra

            // 2) Renglones
            foreach (var idIng in (IngredienteSeleccionados ?? Array.Empty<int>()))
            {
                if (Cantidades != null &&
                    Cantidades.TryGetValue(idIng.ToString(), out var cantStr) &&
                    int.TryParse(cantStr, out var cant) &&
                    cant > 0)
                {
                    _ctx.CompraIngredientes.Add(new CompraIngrediente
                    {
                        IdCompra = m.IdCompra,
                        IdIngrediente = idIng,
                        Cantidad = cant
                    });
                }
            }

            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Compras/Editar/5
        [HttpGet]
        public async Task<IActionResult> Editar(int? id)
        {
            if (id is null) return NotFound();

            var m = await _ctx.Compra
                .Include(c => c.CompraIngredientes) // para marcar seleccionados en la vista
                .FirstOrDefaultAsync(c => c.IdCompra == id);

            if (m is null) return NotFound();

            ViewData["UsuarioId"] = new SelectList(_ctx.Users.AsNoTracking(), "Id", "Email", m.UsuarioId);
            ViewData["Ingredientes"] = await _ctx.Ingrediente.AsNoTracking().OrderBy(i => i.Nombre).ToListAsync();

            return View(m); // => Views/Compras/Editar.cshtml
        }

        // POST: /Compras/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(
            int id,
            [Bind("IdCompra,Fecha,UsuarioId")] Compra m,
            int[] IngredienteSeleccionados,
            Dictionary<string, string> Cantidades)
        {
            if (id != m.IdCompra) return NotFound();

            // Validación de usuario
            if (string.IsNullOrWhiteSpace(m.UsuarioId) || !await _ctx.Users.AnyAsync(u => u.Id == m.UsuarioId))
                ModelState.AddModelError(nameof(m.UsuarioId), "Usuario inexistente o no seleccionado.");

            if (!ModelState.IsValid)
            {
                // Recargar combos y selección previa
                ViewData["UsuarioId"] = new SelectList(_ctx.Users.AsNoTracking(), "Id", "Email", m.UsuarioId);
                ViewData["Ingredientes"] = await _ctx.Ingrediente.AsNoTracking().OrderBy(i => i.Nombre).ToListAsync();

                // volver a cargar renglones para que la vista marque los check
                m.CompraIngredientes = await _ctx.CompraIngredientes
                    .Where(ci => ci.IdCompra == id)
                    .ToListAsync();

                return View(m);
            }

            // Actualizar cabecera
            _ctx.Entry(m).State = EntityState.Modified;
            await _ctx.SaveChangesAsync();

            // Reemplazar renglones (si el form permite editarlos aquí)
            var actuales = _ctx.CompraIngredientes.Where(ci => ci.IdCompra == id);
            _ctx.CompraIngredientes.RemoveRange(actuales);

            foreach (var idIng in (IngredienteSeleccionados ?? Array.Empty<int>()))
            {
                int cant = 0;
                if (Cantidades != null &&
                    Cantidades.TryGetValue(idIng.ToString(), out var cantStr) &&
                    int.TryParse(cantStr, out var parsed) &&
                    parsed > 0)
                {
                    cant = parsed;
                }

                if (cant > 0)
                {
                    _ctx.CompraIngredientes.Add(new CompraIngrediente
                    {
                        IdCompra = id,
                        IdIngrediente = idIng,
                        Cantidad = cant
                    });
                }
            }

            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Compras/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();

            var m = await _ctx.Compra
                .Include(c => c.Usuario)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.IdCompra == id);

            return m is null ? NotFound() : View(m);
        }

        // POST: /Compras/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var m = await _ctx.Compra.FindAsync(id);
            if (m != null)
            {
                _ctx.Compra.Remove(m);
                await _ctx.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
