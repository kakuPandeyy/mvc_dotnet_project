using bookStore.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace bookStore.Controllers
{
  
    public class CategoryController : Controller
    {
        private readonly  ApplicationDbContext _db;

        public CategoryController(ApplicationDbContext dbContext )
        {
            _db = dbContext;
        }
        // GET: CategoryController
        public async Task<ActionResult> Index()
        {
            var categories = await _db.Categories.AsNoTracking().ToListAsync();

            return View(categories);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ActionName("Create")]
        public IActionResult CreatePOST(Category category)
        {
            bool alreadyExist = _db.Categories.Any(c => c.Name == category.Name );
            
            if (alreadyExist)
            {
                ModelState.AddModelError("","Already Exist this Category");
            }



            if (ModelState.IsValid)
            {
             _db.Categories.Add(category);
            _db.SaveChanges();
            TempData["Success"] = "Category has been added successfully";
            return RedirectToAction("Index");
            }
            else
            {
                return View();
            }

            
        }

    }
}
