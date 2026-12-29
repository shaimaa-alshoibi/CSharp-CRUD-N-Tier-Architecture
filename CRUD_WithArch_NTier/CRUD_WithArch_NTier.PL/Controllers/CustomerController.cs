using CRUD_WithArch_NTier.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CRUD_WithArch_NTier.PL.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }
        public IActionResult Index()
        {
            var customers = _customerService.GetAllCustomers();
            return View(customers);
        }
        public IActionResult Details(int id)
        {
            var customer = _customerService.GetCustomerById(id);
            return View(customer);
        }
        public IActionResult Create()
        {
            
            return View();
        }

    }
}
