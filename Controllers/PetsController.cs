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
    public class PetsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PetsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Pets
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Pets.Include(p => p.User);
            return View(await applicationDbContext.ToListAsync());
        }

        public async Task<IActionResult> Dashboard()
        {
            var applicationDbContext = _context.Pets.Include(p => p.User);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Pets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pet = await _context.Pets
                .Include(p => p.User)
                .FirstOrDefaultAsync(m => m.petId == id);
            if (pet == null)
            {
                return NotFound();
            }

            return View(pet);
        }

        // GET: Pets/Create
        public IActionResult Create()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "PhoneNumber");
            return View();
        }

        // POST: Pets/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PetViewModel model)
        {
            var file = HttpContext.Request.Form.Files;
            if (file.Count > 0)
            {
                string imagePath = Guid.NewGuid().ToString() + Path.GetExtension(file[0].FileName);
                var fileStream = new FileStream(Path.Combine("wwwroot/", "Images", imagePath), FileMode.Create);
                file[0].CopyTo(fileStream);
                model.PImage = imagePath;
            }
            else if (model.PImage == null && model.petId == 0)
            {
                model.PImage = "DefaultImage.png";
            }
            else
            {
                model.PImage = model.PImage;
            }
            if (ModelState.IsValid)
            {
                
                Pet pet = new Pet();
                pet.petId=model.petId;
                pet.petName=model.petName;
                pet.Age=model.Age;
                pet.petType=model.petType;
                pet.Gender=model.Gender;
                pet.Discription=model.Discription;
                pet.Location=model.Location;
                pet.PImage=model.PImage;
                pet.UserId=model.UserId;
                _context.Add(pet);

                await _context.SaveChangesAsync();
                return RedirectToAction("Home","Home");
            }
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "PhoneNumber", model.UserId);


            return View(model);
        }


        public IActionResult CreateAdmin()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "PhoneNumber");
            return View();
        }

        // POST: Pets/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAdmin(PetViewModel model)
        {
            var file = HttpContext.Request.Form.Files;
            if (file.Count > 0)
            {
                string imagePath = Guid.NewGuid().ToString() + Path.GetExtension(file[0].FileName);
                var fileStream = new FileStream(Path.Combine("wwwroot/", "Images", imagePath), FileMode.Create);
                file[0].CopyTo(fileStream);
                model.PImage = imagePath;
            }
            else if (model.PImage == null && model.petId == 0)
            {
                model.PImage = "DefaultImage.png";
            }
            else
            {
                model.PImage = model.PImage;
            }
            if (ModelState.IsValid)
            {

                Pet pet = new Pet();
                pet.petId = model.petId;
                pet.petName = model.petName;
                pet.Age = model.Age;
                pet.petType = model.petType;
                pet.Gender = model.Gender;
                pet.Discription = model.Discription;
                pet.Location = model.Location;
                pet.PImage = model.PImage;
                pet.UserId = model.UserId;
                _context.Add(pet);

                await _context.SaveChangesAsync();
                return RedirectToAction("Dashboard", "Pets");
            }
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "PhoneNumber", model.UserId);


            return View(model);
        }




        // GET: Pets/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pet = await _context.Pets.FindAsync(id);
            if (pet == null)
            {
                return NotFound();
            }
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "PhoneNumber", pet.UserId);
            return View(pet);
        }

        // POST: Pets/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Pet pet)
        {
            if (id != pet.petId)
                return NotFound();

            
            var existingPet = await _context.Pets.AsNoTracking().FirstOrDefaultAsync(p => p.petId == id);
            if (existingPet == null)
                return NotFound();

            
            var file = HttpContext.Request.Form.Files;
            if (file.Count > 0)
            {
                string imagePath = Guid.NewGuid().ToString() + Path.GetExtension(file[0].FileName);
                var fileStream = new FileStream(Path.Combine("wwwroot/Images", imagePath), FileMode.Create);
                file[0].CopyTo(fileStream);
                pet.PImage = imagePath;
            }
            else
            {
                pet.PImage = existingPet.PImage;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pet);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Pets.Any(e => e.petId == pet.petId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction("Dashboard","Pets");
            }

            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "PhoneNumber", pet.UserId);
            return View(pet);
        }

        // GET: Pets/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pet = await _context.Pets
                .Include(p => p.User)
                .FirstOrDefaultAsync(m => m.petId == id);
            if (pet == null)
            {
                return NotFound();
            }

            return View(pet);
        }

        // POST: Pets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet != null)
            {
                _context.Pets.Remove(pet);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Dashboard","Pets");
        }

        private bool PetExists(int id)
        {
            return _context.Pets.Any(e => e.petId == id);
        }
    }
}
