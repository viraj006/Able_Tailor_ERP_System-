using Able_Tailor_ERP_System.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Able_Tailor_ERP_System.Controllers
{
    public class Orders : Controller
    {
        private readonly OrderRepository _repository;

        public Orders(OrderRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var orders = _repository.GetAll();
            return View(orders);
        }
    }
}
