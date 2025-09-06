using CrudAppUsingADO.Models;
using Microsoft.AspNetCore.Mvc;

namespace CrudAppUsingADO.Controllers
{
    public class WishController : Controller
    {
        private readonly WishDBContext _db;

        public WishController(WishDBContext db)
        {
            _db = db;
        }
        public IActionResult List(string? search)
        {
            var wishes = _db.GetAllWishes();

            if (!string.IsNullOrWhiteSpace(search)) {

                search = search.ToLower();
                wishes=wishes.Where(w=>(!string.IsNullOrEmpty(w.Title)&&w.Title.ToLower().Contains(search))||
                    (!string.IsNullOrEmpty(w.Description)&&w.Description.ToLower().Contains(search))).ToList();

            
            }
           
            return View(wishes); 
        }

        // GET: Create (show empty form)
        public IActionResult Create()
        {
            return View();   // returns empty form
        }

        // POST: Create (save to DB)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Wish wish)
        {
            if (ModelState.IsValid)
            {
                bool check = _db.AddWish(wish);

                if (check)
                {
                    TempData["msg"] = "Wish Added Successfully ✅";
                    return RedirectToAction("List");
                }

                TempData["msg"] = "❌ Failed to add wish.";
            }

            // Return view with the entered model to show validation errors
            return View(wish);
        }

        // GET: Edit - show form with data for given Id
        public IActionResult Edit(int Id)
        {
            var wish = _db.GetAllWishes().Find(w => w.Id == Id);
            if (wish == null)
            {
                return NotFound();
            }
            return View(wish);
        }
        // POST: Edit - update existing wish
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Wish wish)
        {
            if (ModelState.IsValid)
            {
                bool updated = _db.UpdateWish(wish); // You should have this method implemented

                if (updated)
                {
                    TempData["msg"] = "Wish Updated Successfully ✅";
                    return RedirectToAction("List");
                }
                TempData["msg"] = "❌ Failed to update wish.";
            }
            return View(wish);
        }

        public IActionResult Delete(int Id)
        {
            var wish = _db.GetAllWishes().Find(w => w.Id == Id);
            if (wish == null)
            {
                return NotFound();
            }
            return View(wish);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int Id)
        {
            bool deleted = _db.DeleteWish(Id); // You need to implement this method

            if (deleted)
            {
                TempData["msg"] = "Wish Deleted Successfully ✅";
                return RedirectToAction("List");
            }

            TempData["msg"] = "❌ Failed to delete wish.";
            return RedirectToAction("List");
        }
        public IActionResult Details(int Id)
        {
            var wish = _db.GetAllWishes().Find(w => w.Id == Id);
            if (wish == null)
            {
                return NotFound();
            }
            return View(wish);
        }


    }
}
