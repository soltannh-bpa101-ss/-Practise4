using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication9.Areas.Admin.ViewModels.Reviews;
using WebApplication9.DAL;
using WebApplication9.Models;

namespace WebApplication9.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ReviewController : Controller
    {
        
            private readonly AppDbContext _db;
            public ReviewController(AppDbContext db)
            {
                _db = db;
            }

            public async Task<IActionResult> Index()
            {
                List<Review> reviews = await _db.Reviews
                    .Include(r => r.Product)
                    .ToListAsync();
                return View(reviews);
            }

            public async Task<IActionResult> Add()
            {
                ViewBag.Products = await _db.Products.ToListAsync();
                return View();
            }


            [HttpPost]
            public async Task<IActionResult> Add(CreateReviewVM reviewVM)
            {
                if (!ModelState.IsValid) return View();
                Review review = new Review
                {
                    
                    Comment = reviewVM.Comment,
                    ProductId = reviewVM.ProductId,
                };
                await _db.Reviews.AddAsync(review);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            [HttpPost]
            public async Task<IActionResult> Delete(int? id)
            {
                Review review = await _db.Reviews.FindAsync(id);
                review.IsDeleted = true;
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            [HttpPost]
            public async Task<IActionResult> Restore(int? id)
            {
                Review review = await _db.Reviews.FindAsync(id);
                review.IsDeleted = false;
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
        }
}
