using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pancheria.Data;
using Pancheria.Models;

namespace Pancheria.Controllers
{
    [Authorize]
    public class ProductoIngredientesController : Controller
    {

        private readonly ApplicationDbContext _ctx;
        public ProductoIngredientesController(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<IActionResult> Index()
        {
            var data = await _ctx.ProductoIngredientes
                .Include(pi => pi.Producto)
                .Include(pi => pi.Ingrediente)
                .AsNoTracking()
                .ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> Detalles(int? idProducto, int? idIngrediente)
        {
            if (idProducto is null || idIngrediente is null) return NotFound();
            var item = await _ctx.ProductoIngredientes
                .Include(pi => pi.Producto).Include(pi => pi.Ingrediente)
                .AsNoTracking()
                .FirstOrDefaultAsync(pi => pi.IdProducto == idProducto && pi.IdIngrediente == idIngrediente);
            return item is null ? NotFound() : View(item);
        }

        public IActionResult Crear()
        {
            ViewData["IdProducto"] = new SelectList(_ctx.Producto.AsNoTracking(), "IdProducto", "Nombre");
            ViewData["IdIngrediente"] = new SelectList(_ctx.Ingrediente.AsNoTracking(), "IdIngrediente", "Nombre");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear([Bind("IdProducto,IdIngrediente,Cantidad")] ProductoIngrediente m)
        {
            if (!await _ctx.Producto.AnyAsync(p => p.IdProducto == m.IdProducto))
                ModelState.AddModelError("IdProducto", "Producto inexistente");
            if (!await _ctx.Ingrediente.AnyAsync(i => i.IdIngrediente == m.IdIngrediente))
                ModelState.AddModelError("IdIngrediente", "Ingrediente inexistente");

            var dup = await _ctx.ProductoIngredientes.AnyAsync(pi => pi.IdProducto == m.IdProducto && pi.IdIngrediente == m.IdIngrediente);
            if (dup) ModelState.AddModelError(string.Empty, "La combinación Producto-Ingrediente ya existe.");

            if (!ModelState.IsValid)
            {
                ViewData["IdProducto"] = new SelectList(_ctx.Producto, "IdProducto", "Nombre", m.IdProducto);
                ViewData["IdIngrediente"] = new SelectList(_ctx.Ingrediente, "IdIngrediente", "Nombre", m.IdIngrediente);
                return View(m);
            }

            _ctx.Add(m);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Editar(int? idProducto, int? idIngrediente)
        {
            if (idProducto is null || idIngrediente is null) return NotFound();
            var m = await _ctx.ProductoIngredientes.FindAsync(idProducto, idIngrediente);
            if (m is null) return NotFound();
            ViewData["IdProducto"] = new SelectList(_ctx.Producto, "IdProducto", "Nombre", m.IdProducto);
            ViewData["IdIngrediente"] = new SelectList(_ctx.Ingrediente, "IdIngrediente", "Nombre", m.IdIngrediente);
            return View(m);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int idProducto, int idIngrediente, [Bind("IdProducto,IdIngrediente,Cantidad")] ProductoIngrediente m)
        {
            if (idProducto != m.IdProducto || idIngrediente != m.IdIngrediente) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewData["IdProducto"] = new SelectList(_ctx.Producto, "IdProducto", "Nombre", m.IdProducto);
                ViewData["IdIngrediente"] = new SelectList(_ctx.Ingrediente, "IdIngrediente", "Nombre", m.IdIngrediente);
                return View(m);
            }

            _ctx.Update(m);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? idProducto, int? idIngrediente)
        {
            if (idProducto is null || idIngrediente is null) return NotFound();
            var m = await _ctx.ProductoIngredientes
                .Include(x => x.Producto).Include(x => x.Ingrediente)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.IdProducto == idProducto && x.IdIngrediente == idIngrediente);
            return m is null ? NotFound() : View(m);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int idProducto, int idIngrediente)
        {
            var m = await _ctx.ProductoIngredientes.FindAsync(idProducto, idIngrediente);
            if (m != null)
            {
                _ctx.ProductoIngredientes.Remove(m);
                await _ctx.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
