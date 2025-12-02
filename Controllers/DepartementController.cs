using Microsoft.AspNetCore.Mvc;
using Models;
using Services;
namespace WebGesEmp.Controllers
{
    public class DepartementController : Controller
    {
        private readonly IDepartementService _departementService;
        private readonly ILogger<DepartementController> _logger;
        public DepartementController(IDepartementService departementService,ILogger<DepartementController> logger)
        {
            _departementService = departementService;
            _logger = logger;
        }
        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                var departements = _departementService.GetAllDepartements();
                return View(departements);
            }
            catch(Exception)
            {
                _logger.LogError( "Erreur lors de la récupération des départements.");
               return View( new List<Departement>());
            }
            
        }

        [HttpPost]
        public IActionResult Create()
        {
            return View();
        }
    }
}
