using Able_Tailor_ERP_System.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Able_Tailor_ERP_System.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserRepository _repository;

        public AccountController(UserRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Login()
        {
            return View();
        }
    }
}
