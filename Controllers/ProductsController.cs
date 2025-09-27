using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Renad_FinalProject.Models;

namespace Renad_FinalProject.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Products.Include(p => p.User);
            return View(await applicationDbContext.ToListAsync());
        }
        public async Task<IActionResult> Dashboard()
        {
            var applicationDbContext = _context.Products.Include(p => p.User);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.User)
                .FirstOrDefaultAsync(m => m.productId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "PhoneNumber");
            return View();
        }

        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( Product product)
        {

            var file = HttpContext.Request.Form.Files;
            if (file.Count > 0)
            {
                string imagePath = Guid.NewGuid().ToString() + Path.GetExtension(file[0].FileName);
                var fileStream = new FileStream(Path.Combine("wwwroot/", "Images", imagePath), FileMode.Create);
                file[0].CopyTo(fileStream);
                product.PImage = imagePath;
            }
            else if (product.PImage == null && product.productId == 0)
            {
                product.PImage = "DefaultImage.png";
            }
            else
            {
                product.PImage = product.PImage;
            }
            
                if (ModelState.IsValid)
                {
                    _context.Add(product);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Home","Home");
                }
                ViewData["UserId"] = new SelectList(_context.Users, "UserId", "PhoneNumber", product.UserId);
                return View(product);
            }


        public IActionResult CreateAdmin()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "PhoneNumber");
            return View();
        }

        // POST: Products/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAdmin(Product product)
        {

            var file = HttpContext.Request.Form.Files;
            if (file.Count > 0)
            {
                string imagePath = Guid.NewGuid().ToString() + Path.GetExtension(file[0].FileName);
                var fileStream = new FileStream(Path.Combine("wwwroot/", "Images", imagePath), FileMode.Create);
                file[0].CopyTo(fileStream);
                product.PImage = imagePath;
            }
            else if (product.PImage == null && product.productId == 0)
            {
                product.PImage = "DefaultImage.png";
            }
            else
            {
                product.PImage = product.PImage;
            }

            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction("Dashboard", "Products");
            }
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "PhoneNumber", product.UserId);
            return View(product);
        }


        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "PhoneNumber", product.UserId);
            return View(product);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("productId,Name,Description,Category,Price,PImage,UserId")] Product product)
        {
            if (id != product.productId)
            {
                return NotFound();
            }

            
            var file = HttpContext.Request.Form.Files;
            if (file.Count > 0)
            {
               
                string imagePath = Guid.NewGuid().ToString() + Path.GetExtension(file[0].FileName);
                var fileStream = new FileStream(Path.Combine("wwwroot/Images", imagePath), FileMode.Create);
                file[0].CopyTo(fileStream);
                product.PImage = imagePath;
            }
            else
            {
          
                var existingProduct = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.productId == id);
                if (existingProduct != null)
                {
                    product.PImage = existingProduct.PImage;
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.productId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Dashboard","Products");
            }

            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "PhoneNumber", product.UserId);
            return View(product);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.User)
                .FirstOrDefaultAsync(m => m.productId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Dashboard", "Products");
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.productId == id);
        }
    }
}
