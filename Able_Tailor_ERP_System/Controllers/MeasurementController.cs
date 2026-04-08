using Able_Tailor_ERP_System.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Able_Tailor_ERP_System.Controllers
{
    public class MeasurementController : Controller
    {
        private readonly MeasurementRepository _repository;
        private readonly CustomerRepository _customerRepository;

        public MeasurementController(MeasurementRepository repository, CustomerRepository customerRepository)
        {
            _repository = repository;
            _customerRepository = customerRepository;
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

        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = int.Parse(HttpContext.Session.GetString("UserId"));
            ViewBag.Customers = _customerRepository.GetAll(userId);
            return View();
        }
        //public IActionResult Create(Measurement model)
        //{
        //    _repository.Add(model);
        //    return RedirectToAction("Index");
        //}
    }
}
