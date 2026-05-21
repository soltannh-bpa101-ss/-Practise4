using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebApplication9.DAL;
using WebApplication9.Models;


namespace WebApplication9.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            
            List<Product> products = _context.Products
                .Include(p => p.Reviews)
           .Where(p => !p.IsDeleted)
           .ToList();
            return View(products);
        }


    }
}
