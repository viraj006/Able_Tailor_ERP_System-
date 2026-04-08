using Able_Tailor_ERP_System.Repositories;
using Able_Tailor_ERP_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace Able_Tailor_ERP_System.Controllers
{
    public class InventoryController : Controller
    {
        private readonly InventoryRepository _repository;

        public InventoryController(InventoryRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = int.Parse(HttpContext.Session.GetString("UserId"));
            var items = _repository.GetAll(userId);
            return View(items);
        }

        [HttpPost]
        public IActionResult Create(Able_Tailor_ERP_System.Models.Inventory item)
        {
            if (HttpContext.Session.GetString("Username") == null) return RedirectToAction("Login", "Account");
            int userId = int.Parse(HttpContext.Session.GetString("UserId"));

            if (ModelState.IsValid)
            {
                item.UserId = userId;
                _repository.AddItem(item);
                return RedirectToAction("Index");
            }
            return View("Index", _repository.GetAll(userId));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("Username") == null) return Unauthorized();
            int userId = int.Parse(HttpContext.Session.GetString("UserId"));

            var item = _repository.GetById(id, userId);
            if (item == null) return NotFound();
            return Json(item);
        }

        [HttpPost]
        public IActionResult Edit(Able_Tailor_ERP_System.Models.Inventory item)
        {
            if (HttpContext.Session.GetString("Username") == null) return RedirectToAction("Login", "Account");
            int userId = int.Parse(HttpContext.Session.GetString("UserId"));

            if (ModelState.IsValid)
            {
                item.UserId = userId;
                _repository.UpdateItem(item);
                return RedirectToAction("Index");
            }
            return View("Index", _repository.GetAll(userId));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("Username") == null) return RedirectToAction("Login", "Account");
            int userId = int.Parse(HttpContext.Session.GetString("UserId"));

            _repository.DeleteItem(id, userId);
            return RedirectToAction("Index");
        }
    }
}
