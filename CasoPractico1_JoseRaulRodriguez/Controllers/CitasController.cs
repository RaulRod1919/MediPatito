using CasoPractico1_JoseRaulRodriguez.Data;
using CasoPractico1_JoseRaulRodriguez.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CasoPractico1_JoseRaulRodriguez.Controllers
{
    public class CitasController : Controller
    {

        private readonly AppDbContext _context;

        public CitasController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            return View(await _context.SERVICIOS.ToListAsync());
        }

        public async Task<IActionResult> Buscar()
        {
            return View();
        }

        public async Task<IActionResult> DetalleCita(int id)
        {
            CitasModel cita = _context.CITAS.Find(id);
            if (cita == null) {

                TempData["error"] = "Estimado usuario, no se ha encontrado la cita, favor realice una";
                return RedirectToAction("Index");
            }

            cita.Servicio = _context.SERVICIOS.Find(cita.IdServicio);

            return View(cita);
        }

        public IActionResult Reserva(int idServicio) 
        {
            CitasModel cita = new CitasModel();
            cita.IdServicio = idServicio;
            ServiciosModel servicio = _context.SERVICIOS.Find(cita.IdServicio);
            cita.MontoTotal = (servicio.Monto * (servicio.IVA * 0.01m)) + servicio.Monto;
            return View(cita);
        }

        [HttpPost]
        public async Task<IActionResult> Reserva(CitasModel cita)
        {
            if (cita == null) {
                TempData["error"] = "Estimado usuario, digite los datos de la cita";
                return View();
            }

            cita.FechaDeRegistro = DateTime.Now;
            _context.CITAS.Add(cita);
            _context.SaveChanges();
            TempData["success"] = "Estimado usuario, la cita se a reservado con exito";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> VerCita(int idServicio)
        {
            ServiciosModel servicio = _context.SERVICIOS.Find(idServicio);
            TempData["servicio"] = servicio.Nombre;
            var citas = await _context.CITAS.Where(c => c.IdServicio == idServicio).ToListAsync();
            if(citas.Count == 0)
            {
                TempData["error"] = "No hay citas disponibles para este servicio";
                return RedirectToAction("Index", "Servicios");
            }
            return View(citas);
        }

    }
}
