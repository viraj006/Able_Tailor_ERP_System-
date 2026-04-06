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
            var data = _repository.GetAll();
            return View(data);
        }
    }
}
