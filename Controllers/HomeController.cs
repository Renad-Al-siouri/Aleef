using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Renad_FinalProject.Models;
using System.Diagnostics;

namespace Renad_FinalProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        
        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

       

        public async Task<IActionResult> Index()
        {
            ViewBag.Pets = await _context.Pets.Include(p => p.User).ToListAsync();
            ViewBag.Products = await _context.Products.Include(p => p.User).ToListAsync();
         return View();
        }
        public async Task<IActionResult> Home()
        {
            ViewBag.Pets = await _context.Pets.Include(p => p.User).ToListAsync();
            ViewBag.Products = await _context.Products.Include(p => p.User).ToListAsync();
            return View();
        }

        
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
