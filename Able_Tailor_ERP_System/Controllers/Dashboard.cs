using Able_Tailor_ERP_System.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Able_Tailor_ERP_System.Controllers
{
    public class Dashboard : Controller
    {
        private readonly OrderRepository _orderRepository;
        private readonly CustomerRepository _customerRepository;
        private readonly IncomeRepository _incomeRepository;

        public Dashboard(OrderRepository orderRepository, CustomerRepository customerRepository, IncomeRepository incomeRepository)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _incomeRepository = incomeRepository;
        }

        public IActionResult Index()
        {
            // The dashboard now has full access to the LocalDB!
            // Passing the counts or full data to the dashboard view can be done here.
            return View();
        }
    }
}
