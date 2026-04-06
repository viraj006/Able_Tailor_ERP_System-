using Able_Tailor_ERP_System.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Able_Tailor_ERP_System.Controllers
{
    public class MeasurementController : Controller
    {
        private readonly MeasurementRepository _repository;

        public MeasurementController(MeasurementRepository repository)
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
