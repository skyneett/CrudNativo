using CrudNativo.Data;
using CrudNativo.Models;
using Microsoft.AspNetCore.Mvc;

namespace CrudNativo.Controllers
{
    public class ProductosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ------------------------ INDEX ----------------------------------------------
        public IActionResult Index()
        {
            var productos = _context.Productos.ToList();
            return View(productos);
        }

        // ------------------------ CREATE (GET) ---------------------------------------
        public IActionResult Create()
        {
            return View();
        }

        // ------------------------ CREATE (POST) --------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Producto producto)
        {
            if (ModelState.IsValid)
            {
                _context.Productos.Add(producto);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }

        // ------------------------ EDIT (GET) -----------------------------------------
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
                return NotFound();

            var producto = _context.Productos.Find(id);
            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // ------------------------ EDIT (POST) ----------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Producto producto)
        {
            if (ModelState.IsValid)
            {
                _context.Productos.Update(producto);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }

        // ------------------------ DELETE (GET) ---------------------------------------
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
                return NotFound();

            var producto = _context.Productos.Find(id);
            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // ------------------------ DELETE (POST) --------------------------------------
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var producto = _context.Productos.Find(id);
            if (producto == null)
                return NotFound();

            _context.Productos.Remove(producto);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
