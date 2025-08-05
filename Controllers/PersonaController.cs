using Crud_AppPersona.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Crud_AppPersona.Controllers
{
    public class PersonaController(PersonaDbContext context) : Controller
    {
        private readonly PersonaDbContext _context = context;
        public async Task<IActionResult> Index()
        {
            var personas = await _context.Personas.ToListAsync();
            return View(personas);
        }
    }
}
