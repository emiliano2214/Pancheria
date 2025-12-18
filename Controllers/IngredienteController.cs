    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using Pancheria.Data;
    using Pancheria.Models;

    namespace Pancheria.Controllers
    {
        [Authorize]
        public class IngredienteController : Controller
        {
            private readonly ApplicationDbContext _ctx;
            public IngredienteController(ApplicationDbContext ctx) => _ctx = ctx;

            public async Task<IActionResult> Index()
                => View(await _ctx.Ingrediente.AsNoTracking().ToListAsync());

            public async Task<IActionResult> Detalles(int? id)
            {
                if (id is null) return NotFound();
                var ing = await _ctx.Ingrediente
                    .Include(i => i.ProductoIngredientes).ThenInclude(pi => pi.Producto)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(i => i.IdIngrediente == id);
                return ing is null ? NotFound() : View(ing);
            }

            public IActionResult Crear() => View();

            [HttpPost, ValidateAntiForgeryToken]
            public async Task<IActionResult> Crear([Bind("IdIngrediente,Nombre,PrecioCompra,UnidadMedida")] Ingrediente m)
            {
                if (!ModelState.IsValid) return View(m);
                _ctx.Add(m);
                await _ctx.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            public async Task<IActionResult> Editar(int? id)
            {
                if (id is null) return NotFound();
                var ing = await _ctx.Ingrediente.FindAsync(id);
                return ing is null ? NotFound() : View(ing);
            }

            [HttpPost, ValidateAntiForgeryToken]
            public async Task<IActionResult> Editar(int id, [Bind("IdIngrediente,Nombre,PrecioCompra,UnidadMedida")] Ingrediente m)
            {
                if (id != m.IdIngrediente) return NotFound();
                if (!ModelState.IsValid) return View(m);

                try { _ctx.Update(m); await _ctx.SaveChangesAsync(); return RedirectToAction(nameof(Index)); }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _ctx.Ingrediente.AnyAsync(e => e.IdIngrediente == id)) return NotFound();
                    throw;
                }
            }

            public async Task<IActionResult> Delete(int? id)
            {
                if (id is null) return NotFound();
                var ing = await _ctx.Ingrediente.AsNoTracking().FirstOrDefaultAsync(i => i.IdIngrediente == id);
                return ing is null ? NotFound() : View(ing);
            }

            [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
            public async Task<IActionResult> DeleteConfirmed(int id)
            {
                var ing = await _ctx.Ingrediente.FindAsync(id);
                if (ing != null)
                {
                    _ctx.Ingrediente.Remove(ing);
                    await _ctx.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Index));
            }
        }
    }
