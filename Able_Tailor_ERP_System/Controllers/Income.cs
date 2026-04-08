using Able_Tailor_ERP_System.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Able_Tailor_ERP_System.Controllers
{
    public class Income : Controller
    {
        private readonly IncomeRepository _repository;

        public Income(IncomeRepository repository)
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
            var data = _repository.GetAll(userId);
            return View(data);
        }
    }
}
