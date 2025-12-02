using Microsoft.AspNetCore.Mvc;

namespace WebGesEmp.Controllers
{
    public class EmployeController : Controller
    {
        public EmployeController()
        {
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create()
        {
            return View();
        }
    }
}
