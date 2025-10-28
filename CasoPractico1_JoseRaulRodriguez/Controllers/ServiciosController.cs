using CasoPractico1_JoseRaulRodriguez.Data;
using CasoPractico1_JoseRaulRodriguez.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CasoPractico1_JoseRaulRodriguez.Controllers
{
    public class ServiciosController : Controller
    {

        private readonly AppDbContext _context;

        public ServiciosController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.SERVICIOS.ToListAsync());
        }

        public IActionResult Registro() {

            return View();
        
        }

        [HttpPost]
        public async Task<IActionResult> Registro(ServiciosModel servicio)
        {
            if (servicio == null)
            {
                TempData["error"] = "Debe agregar los datos del servicio";
                return View();
            }

            servicio.FechaDeRegistro = DateTime.Now;
            servicio.FechaDeModificacion = DateTime.Now;
            _context.SERVICIOS.Add(servicio);
            _context.SaveChanges();
            TempData["success"] = "Servicio regististrado";
            return View();
        }

        public async Task<IActionResult> Editar(int id)
        {
            ServiciosModel servicio = _context.SERVICIOS.Find(id);
            return View(servicio);

        }

        [HttpPost]
        public async Task<IActionResult> Editar(ServiciosModel servicio)
        {
            if (servicio == null)
            {
                TempData["error"] = "Debe digitar los datos del servicio";
                return View();
            }

            servicio.FechaDeModificacion = DateTime.Now;
            _context.SERVICIOS.Update(servicio);
            _context.SaveChanges();
            TempData["success"] = "Servicio editado con exito";
            return View();
        }
    }
}
