using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AcademiaMusicaMVC.Models;

namespace AcademiaMusicaMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly AcademiaDbContext _context;

        // Le pasamos el DbContext al Home para poder consultar la BD
        public HomeController(AcademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Contamos dinámicamente cuántas matrículas tienen Activo = true
            int totalActivos = await _context.Matriculas.CountAsync(m => m.Activo);
            
            // Pasamos ese número a la vista usando ViewData
            ViewData["EstudiantesActivos"] = totalActivos;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}