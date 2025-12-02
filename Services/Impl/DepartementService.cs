using Data;
using Models;
namespace Services
{
    public class DepartementService : IDepartementService
{
    private readonly GesEmpDbContext _context;
    private readonly ILogger<DepartementService> _logger;

    public DepartementService(GesEmpDbContext context, ILogger<DepartementService> logger )
    {
        _context = context;
        _logger = logger;
    }
    public IEnumerable<Departement> GetAllDepartements()
    {
        // Implémentation pour récupérer tous les départements
      try
        {
            return _context.Departements.ToList()
            .Where(d => d.IsActive)
            .OrderByDescending(d => d.DateCreation)
            .ToList();
        }
        catch (Exception)
        {
            _logger.LogError( "Erreur lors de la récupération des départements.");
            throw;
        }
    }
}
}