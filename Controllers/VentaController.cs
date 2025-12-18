using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pancheria.Data;
using Pancheria.Models;

namespace Pancheria.Controllers
{
    [Authorize]
    public class VentasController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public VentasController(ApplicationDbContext ctx) => _ctx = ctx;

        public async Task<IActionResult> Index()
        {
            var data = await _ctx.Venta
                .Include(v => v.Producto)
                .Include(v => v.Usuario)
                .AsNoTracking().ToListAsync();
            return View(data);
        }

        public async Task<IActionResult> Detalles(int? id)
        {
            if (id is null) return NotFound();

            var venta = await _ctx.Venta
                .Include(v => v.Producto)
                .Include(v => v.Usuario)
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.IdVenta == id);

            if (venta is null) return NotFound();

            // 🔧 fuerza la vista correcta:
            return View("~/Views/Ventas/Detalles.cshtml", venta);
        }

        public IActionResult Crear()
        {
            ViewData["IdProducto"] = new SelectList(_ctx.Producto.AsNoTracking(), "IdProducto", "Nombre");
            ViewData["UsuarioId"] = new SelectList(_ctx.Users.AsNoTracking(), "Id", "UserName");
            return View(new Venta { Fecha = DateTime.Now });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(
    [Bind("Fecha,Cantidad,PrecioUnitario,IdProducto,UsuarioId")] Venta m)
        {
            if (!await _ctx.Producto.AnyAsync(p => p.IdProducto == m.IdProducto))
                ModelState.AddModelError(nameof(m.IdProducto), "Producto inexistente");

            if (!await _ctx.Users.AnyAsync(u => u.Id == m.UsuarioId))
                ModelState.AddModelError(nameof(m.UsuarioId), "Usuario inexistente");

            if (m.Cantidad <= 0)
                ModelState.AddModelError(nameof(m.Cantidad), "La cantidad debe ser mayor a 0.");

            // Si no vino el precio, tomarlo del producto
            if (m.PrecioUnitario <= 0)
            {
                m.PrecioUnitario = await _ctx.Producto
                    .Where(p => p.IdProducto == m.IdProducto)
                    .Select(p => p.PrecioVenta)   
                    .FirstOrDefaultAsync();
                if (m.PrecioUnitario <= 0)
                    ModelState.AddModelError(nameof(m.PrecioUnitario), "Precio unitario inválido.");
            }

            if (!ModelState.IsValid)
            {
                ViewData["IdProducto"] = new SelectList(_ctx.Producto.AsNoTracking(), "IdProducto", "Nombre", m.IdProducto);
                ViewData["UsuarioId"] = new SelectList(_ctx.Users.AsNoTracking(), "Id", "UserName", m.UsuarioId);
                return View(m);
            }

            _ctx.Venta.Add(m);
            await _ctx.SaveChangesAsync();   
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Editar(int? id)
        {
            if (id is null) return NotFound();
            var m = await _ctx.Venta.FindAsync(id);
            if (m is null) return NotFound();

            ViewData["IdProducto"] = new SelectList(_ctx.Producto, "IdProducto", "Nombre", m.IdProducto);
            ViewData["UsuarioId"] = new SelectList(_ctx.Users, "Id", "UserName", m.UsuarioId);
            return View(m);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("IdVenta,Fecha,Cantidad,PrecioUnitario,IdProducto,UsuarioId")] Venta m)
        {
            if (id != m.IdVenta) return NotFound();
            if (!ModelState.IsValid)
            {
                ViewData["IdProducto"] = new SelectList(_ctx.Producto, "IdProducto", "Nombre", m.IdProducto);
                ViewData["UsuarioId"] = new SelectList(_ctx.Users, "Id", "UserName", m.UsuarioId);
                return View(m);
            }

            _ctx.Update(m);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            var m = await _ctx.Venta
                .Include(v => v.Producto).Include(v => v.Usuario)
                .AsNoTracking().FirstOrDefaultAsync(v => v.IdVenta == id);
            return m is null ? NotFound() : View(m);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var m = await _ctx.Venta.FindAsync(id);
            if (m != null)
            {
                _ctx.Venta.Remove(m);
                await _ctx.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
