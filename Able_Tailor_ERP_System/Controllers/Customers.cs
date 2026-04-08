using Able_Tailor_ERP_System.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Able_Tailor_ERP_System.Controllers
{
    public class Customers : Controller
    {
        private readonly CustomerRepository _repository;

        public Customers(CustomerRepository repository)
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
            var customers = _repository.GetAll(userId);
            return View(customers);
        }
    }
}
