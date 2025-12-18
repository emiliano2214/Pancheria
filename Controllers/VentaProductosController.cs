using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pancheria.Data;
using Pancheria.Models;

namespace Pancheria.Controllers
{
    [Authorize]
    public class VentaProductosController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public VentaProductosController(ApplicationDbContext ctx) => _ctx = ctx;

        // GET: VentaProductos
        public async Task<IActionResult> Index()
        {
            var data = await _ctx.VentaProductos
                .Include(vp => vp.Venta)
                .Include(vp => vp.Producto)
                .AsNoTracking()
                .ToListAsync();
            return View(data);
        }

        // GET: VentaProductos/Detalles/5
        public async Task<IActionResult> Detalles(int? id)
        {
            if (id is null) return NotFound();
            var item = await _ctx.VentaProductos
                .Include(vp => vp.Venta)
                .Include(vp => vp.Producto)
                .AsNoTracking()
                .FirstOrDefaultAsync(vp => vp.IdVentaProducto == id);
            return item is null ? NotFound() : View(item);
        }

        // GET: VentaProductos/Create
        public IActionResult Create()
        {
            CargarCombos();
            return View();
        }

        // POST: VentaProductos/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdVentaProducto,IdVenta,IdProducto,Cantidad")] VentaProducto m)
        {
            await ValidarFksYUnicidad(m);

            if (!ModelState.IsValid)
            {
                CargarCombos(m.IdVenta, m.IdProducto);
                return View(m);
            }

            _ctx.Add(m);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: VentaProductos/Editar/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();
            var m = await _ctx.VentaProductos.FindAsync(id);
            if (m is null) return NotFound();

            CargarCombos(m.IdVenta, m.IdProducto);
            return View(m);
        }

        // POST: VentaProductos/Editar/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("IdVentaProducto,IdVenta,IdProducto,Cantidad")] VentaProducto m)
        {
            if (id != m.IdVentaProducto) return NotFound();

            await ValidarFksYUnicidad(m, editando: true);

            if (!ModelState.IsValid)
            {
                CargarCombos(m.IdVenta, m.IdProducto);
                return View(m);
            }

            _ctx.Update(m);
            await _ctx.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: VentaProductos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return NotFound();
            var m = await _ctx.VentaProductos
                .Include(vp => vp.Venta)
                .Include(vp => vp.Producto)
                .AsNoTracking()
                .FirstOrDefaultAsync(vp => vp.IdVentaProducto == id);
            return m is null ? NotFound() : View(m);
        }

        // POST: VentaProductos/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var m = await _ctx.VentaProductos.FindAsync(id);
            if (m != null)
            {
                _ctx.VentaProductos.Remove(m);
                await _ctx.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // ----------------- Helpers -----------------
        private void CargarCombos(int? idVenta = null, int? idProducto = null)
        {
            // Para mostrar algo más descriptivo en ventas, podés armar un campo Display:
            var ventas = _ctx.Venta
                .AsNoTracking()
                .Select(v => new
                {
                    v.IdVenta,
                    Display = "Venta #" + v.IdVenta + " - " + v.Fecha.ToString("yyyy-MM-dd")
                })
                .ToList();

            ViewData["IdVenta"] = new SelectList(ventas, "IdVenta", "Display", idVenta);
            ViewData["IdProducto"] = new SelectList(_ctx.Producto.AsNoTracking(), "IdProducto", "Nombre", idProducto);
        }

        private async Task ValidarFksYUnicidad(VentaProducto m, bool editando = false)
        {
            if (!await _ctx.Venta.AnyAsync(v => v.IdVenta == m.IdVenta))
                ModelState.AddModelError("IdVenta", "La venta indicada no existe.");

            if (!await _ctx.Producto.AnyAsync(p => p.IdProducto == m.IdProducto))
                ModelState.AddModelError("IdProducto", "El producto indicado no existe.");

            // En tu modelo configuraste un índice único (IdVenta, IdProducto)
            var yaExiste = await _ctx.VentaProductos
                .AsNoTracking()
                .AnyAsync(vp =>
                    vp.IdVenta == m.IdVenta &&
                    vp.IdProducto == m.IdProducto &&
                    (!editando || vp.IdVentaProducto != m.IdVentaProducto));

            if (yaExiste)
                ModelState.AddModelError(string.Empty, "Ya existe un ítem para esa combinación Venta–Producto.");
        }
    }
}
