using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol.Plugins;
using WebApplication9.DAL;
using WebApplication9.Models;
using WebApplication9.Utilities.Image;

namespace WebApplication9.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        public ProductController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Product> products = await _db.Products
                 .Include(p => p.Reviews)

                 .ToListAsync();
            return View(products);
        }
        public async Task<IActionResult> Add() 
        { 
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(Product product) 
        {
            if (!ModelState.IsValid) return View(product);
            if (product.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "Zəhmət olmasa şəkil yükləyin");
                return View(product);
            }
            if (!product.ImageFile.ContentType.Contains("image/"))
            {
                ModelState.AddModelError("ImageFile", "File must be an image");
                return View();
            }
            if (!(product.ImageFile.Length < 2 * 1024 * 1024))
            {
                ModelState.AddModelError("ImageFile", "Image file must be maximum 2MB");
                return View();
            }
            product.ImageUrl = product.ImageFile.SaveImage("uploads/products", _env);

           
            _db.Products.Add(product);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public  async Task<IActionResult> Delete(int id)
        {
            Product product = _db.Products.Find(id);
            product.IsDeleted = true;
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Restore(int id)
        {
            Product product = _db.Products.Find(id);
            product.IsDeleted = false;
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            Product product = _db.Products.Find(id);
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> Update(Product product)
        {
            Product oldProduct = _db.Products.Find(product.Id);
            _db.Products.Remove(oldProduct);

           
            oldProduct.Description = product.Description;
            oldProduct.Price = product.Price;
            oldProduct.ImageUrl = product.ImageUrl;
            
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

    }
}
