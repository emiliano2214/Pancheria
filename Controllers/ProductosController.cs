using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pancheria.Data;
using Pancheria.Models;

namespace Pancheria.Controllers
{
    [Authorize]
    public class ProductosController : Controller
    {
        private readonly ApplicationDbContext _ctx;
        public ProductosController(ApplicationDbContext ctx) => _ctx = ctx;

        // GET: Productos
        public async Task<IActionResult> Index()
        {
            var data = await _ctx.Producto.AsNoTracking().ToListAsync();
            return View(data);
        }

        // GET: Productos/Detalles/5
        public async Task<IActionResult> Detalles(int? id)
        {
            if (id is null) return NotFound();

            var producto = await _ctx.Producto
                .Include(p => p.ProductoIngredientes)
                    .ThenInclude(pi => pi.Ingrediente)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.IdProducto == id);

            if (producto == null) return NotFound();
            return View(producto);
        }

        // GET: Productos/Crear
        [HttpGet]
        public IActionResult Crear()
        {
            var producto = new Producto
            {
                // evitar null refs en la vista
                ProductoIngredientes = new List<ProductoIngrediente>()
            };

            ViewData["Ingredientes"] = _ctx.Ingrediente
                .AsNoTracking()
                .OrderBy(i => i.Nombre)
                .ToList();

            return View(producto);
        }

        // POST: Productos/Crear
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear([Bind("IdProducto,Nombre,PrecioVenta,Descripcion")] Producto producto, int[] IngredienteIds)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Ingredientes"] = await _ctx.Ingrediente.AsNoTracking().OrderBy(i => i.Nombre).ToListAsync();
                producto.ProductoIngredientes ??= new List<ProductoIngrediente>();
                return View(producto);
            }

            _ctx.Add(producto);
            await _ctx.SaveChangesAsync();

            if (IngredienteIds?.Length > 0)
            {
                foreach (var idIng in IngredienteIds)
                {
                    _ctx.ProductoIngredientes.Add(new ProductoIngrediente
                    {
                        IdProducto = producto.IdProducto,
                        IdIngrediente = idIng,
                        Cantidad = 1
                    });
                }
                await _ctx.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Productos/Editar/5   <-- FALTABA
        [HttpGet]
        public async Task<IActionResult> Editar(int? id)
        {
            if (id is null) return NotFound();

            var producto = await _ctx.Producto
                .Include(p => p.ProductoIngredientes)
                .FirstOrDefaultAsync(p => p.IdProducto == id);

            if (producto is null) return NotFound();

            ViewData["Ingredientes"] = await _ctx.Ingrediente
                .AsNoTracking()
                .OrderBy(i => i.Nombre)
                .ToListAsync();

            return View(producto);
        }

        // POST: Productos/Editar/5  <-- dejar solo ESTA
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, [Bind("IdProducto,Nombre,PrecioVenta,Descripcion")] Producto producto, int[] IngredienteIds)
        {
            if (id != producto.IdProducto) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewData["Ingredientes"] = await _ctx.Ingrediente.AsNoTracking().OrderBy(i => i.Nombre).ToListAsync();
                // cargar PI para que la vista marque checkeados si hay error
                producto.ProductoIngredientes = await _ctx.ProductoIngredientes
                    .Where(pi => pi.IdProducto == id)
                    .ToListAsync();
                return View(producto);
            }

            // Actualizar datos básicos
            _ctx.Update(producto);
            await _ctx.SaveChangesAsync();

            // Reemplazar ingredientes
            var actuales = _ctx.ProductoIngredientes.Where(pi => pi.IdProducto == id);
            _ctx.ProductoIngredientes.RemoveRange(actuales);

            if (IngredienteIds?.Length > 0)
            {
                foreach (var idIng in IngredienteIds)
                {
                    _ctx.ProductoIngredientes.Add(new ProductoIngrediente
                    {
                        IdProducto = producto.IdProducto,
                        IdIngrediente = idIng,
                        Cantidad = 1
                    });
                }
            }

            await _ctx.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Productos/Borrar/5
        public async Task<IActionResult> Borrar(int? id)
        {
            if (id is null) return NotFound();
            var producto = await _ctx.Producto.AsNoTracking().FirstOrDefaultAsync(m => m.IdProducto == id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        // POST: Productos/Borrar/5
        [HttpPost, ActionName("Borrar"), ValidateAntiForgeryToken]
        public async Task<IActionResult> BorrarConfirmed(int id)
        {
            var producto = await _ctx.Producto.FindAsync(id);
            if (producto != null)
            {
                _ctx.Producto.Remove(producto);
                await _ctx.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
