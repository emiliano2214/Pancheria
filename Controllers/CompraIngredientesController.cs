using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pancheria.Data;
using Pancheria.Models;

namespace Pancheria.Controllers
{
    [Authorize]
    public class CompraIngredientesController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public CompraIngredientesController(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<IActionResult> Index()
        {
            var data = await _ctx.CompraIngredientes
                .Include(ci => ci.Compra)
                .Include(ci => ci.Ingrediente)
                .AsNoTracking().ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> Detalles(int? id)
        {
            if (id is null) return NotFound();
            var item = await _ctx.CompraIngredientes
                .Include(ci => ci.Compra).Include(ci => ci.Ingrediente)
                .AsNoTracking().FirstOrDefaultAsync(ci => ci.Id == id);
            return item is null ? NotFound() : View(item);
        }

        public IActionResult Crear()
        {
            ViewData["IdCompra"] = new SelectList(_ctx.Compra.AsNoTracking(), "IdCompra", "IdCompra");
            ViewData["IdIngrediente"] = new SelectList(_ctx.Ingrediente.AsNoTracking(), "IdIngrediente", "Nombre");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear([Bind("IdCompra,IdIngrediente,Cantidad")] CompraIngrediente m)
        {
            if (!await _ctx.Compra.AnyAsync(c => c.IdCompra == m.IdCompra))
                ModelState.AddModelError("IdCompra", "Compra inexistente");
            if (!await _ctx.Ingrediente.AnyAsync(i => i.IdIngrediente == m.IdIngrediente))
                ModelState.AddModelError("IdIngrediente", "Ingrediente inexistente");

            var dup = await _ctx.CompraIngredientes.AnyAsync(ci => ci.IdCompra == m.IdCompra && ci.IdIngrediente == m.IdIngrediente);
            if (dup) ModelState.AddModelError(string.Empty, "Ya existe ese ingrediente para la compra.");

            if (!ModelState.IsValid)
            {
                ViewData["IdCompra"] = new SelectList(_ctx.Compra, "IdCompra", "IdCompra", m.IdCompra);
                ViewData["IdIngrediente"] = new SelectList(_ctx.Ingrediente, "IdIngrediente", "Nombre", m.IdIngrediente);
                return View(m);
            }

            _ctx.Add(m);
            await _ctx.SaveChangesAsync();
            // Redirigir a los detalles de la compra
            return RedirectToAction("Detalles", "Compras", new { id = m.IdCompra });
        }


        public async Task<IActionResult> Editar(int? id)
        {
            if (id is null) return NotFound();
            var m = await _ctx.CompraIngredientes.FindAsync(id);
            if (m is null) return NotFound();
            ViewData["IdCompra"] = new SelectList(_ctx.Compra, "IdCompra", "IdCompra", m.IdCompra);
            ViewData["IdIngrediente"] = new SelectList(_ctx.Ingrediente, "IdIngrediente", "Nombre", m.IdIngrediente);
            return View(m);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("Id,IdCompra,IdIngrediente,Cantidad")] CompraIngrediente m)
        {
            if (id != m.Id) return NotFound();

            // Verificar unicidad si cambió la combinación
            var dup = await _ctx.CompraIngredientes
                .AnyAsync(ci => ci.Id != m.Id && ci.IdCompra == m.IdCompra && ci.IdIngrediente == m.IdIngrediente);
            if (dup) ModelState.AddModelError(string.Empty, "Ya existe ese ingrediente para la compra.");

            if (!ModelState.IsValid)
            {
                ViewData["IdCompra"] = new SelectList(_ctx.Compra, "IdCompra", "IdCompra", m.IdCompra);
                ViewData["IdIngrediente"] = new SelectList(_ctx.Ingrediente, "IdIngrediente", "Nombre", m.IdIngrediente);
                return View(m);
            }

            _ctx.Update(m);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            var m = await _ctx.CompraIngredientes
                .Include(ci => ci.Compra).Include(ci => ci.Ingrediente)
                .AsNoTracking().FirstOrDefaultAsync(ci => ci.Id == id);
            return m is null ? NotFound() : View(m);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var m = await _ctx.CompraIngredientes.FindAsync(id);
            if (m != null)
            {
                _ctx.CompraIngredientes.Remove(m);
                await _ctx.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
