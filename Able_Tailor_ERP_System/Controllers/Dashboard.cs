using Able_Tailor_ERP_System.Repositories;
using Able_Tailor_ERP_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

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
            if (HttpContext.Session.GetString("Username") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = int.Parse(HttpContext.Session.GetString("UserId"));

            // Define time periods
            var now = DateTime.Now;
            var thirtyDaysAgo = now.AddDays(-30);
            var sixtyDaysAgo = now.AddDays(-60);

            // Fetch Current Period (Last 30 days)
            var currentCustomers = _customerRepository.GetCountInRange(thirtyDaysAgo, now, userId);
            var currentOrders = _orderRepository.GetCountInRange(thirtyDaysAgo, now, userId);
            var currentIncome = _incomeRepository.GetSumInRange(thirtyDaysAgo, now, userId);

            // Fetch Previous Period (30-60 days ago)
            var previousCustomers = _customerRepository.GetCountInRange(sixtyDaysAgo, thirtyDaysAgo, userId);
            var previousOrders = _orderRepository.GetCountInRange(sixtyDaysAgo, thirtyDaysAgo, userId);
            var previousIncome = _incomeRepository.GetSumInRange(sixtyDaysAgo, thirtyDaysAgo, userId);

            var model = new DashboardViewModel
            {
                TotalCustomers = _customerRepository.GetTotalCount(userId),
                TotalOrders = _orderRepository.GetTotalCount(userId),
                PendingOrders = _orderRepository.GetPendingCount(userId),
                TotalIncome = _incomeRepository.GetTotalIncomeSum(userId),
                CustomerGrowth = CalculateGrowth(currentCustomers, previousCustomers),
                OrderGrowth = CalculateGrowth(currentOrders, previousOrders),
                IncomeGrowth = CalculateGrowth((double)currentIncome, (double)previousIncome),
                RecentOrders = _orderRepository.GetRecentOrders(5, userId)
            };

            return View(model);
        }

        private double CalculateGrowth(double current, double previous)
        {
            if (previous == 0)
            {
                return current > 0 ? 100 : 0;
            }
            return Math.Round(((current - previous) / previous) * 100, 1);
        }
    }
}
