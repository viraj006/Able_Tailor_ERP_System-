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
            var items = _repository.GetAll();
            return View(items);
        }

        [HttpPost]
        public IActionResult Create(Able_Tailor_ERP_System.Models.Inventory item)
        {
            if (ModelState.IsValid)
            {
                _repository.AddItem(item);
                return RedirectToAction("Index");
            }
            return View("Index", _repository.GetAll());
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _repository.GetById(id);
            if (item == null) return NotFound();
            return Json(item);
        }

        [HttpPost]
        public IActionResult Edit(Able_Tailor_ERP_System.Models.Inventory item)
        {
            if (ModelState.IsValid)
            {
                _repository.UpdateItem(item);
                return RedirectToAction("Index");
            }
            return View("Index", _repository.GetAll());
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            _repository.DeleteItem(id);
            return RedirectToAction("Index");
        }
    }
}
