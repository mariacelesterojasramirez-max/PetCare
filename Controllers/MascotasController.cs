using Microsoft.AspNetCore.Mvc;
using PetCare.Models;
using System.Collections.Generic;
using System.Linq;

namespace PetCare.Controllers
{
    public class MascotasController : Controller
    {
        private static List<Mascota> _mascotas = new List<Mascota>();
        private static int _nextId = 1;

        public IActionResult Index()
        {
            return View(_mascotas);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new Mascota());
        }

        [HttpPost]
        public IActionResult Crear(Mascota mascota)
        {
            if (ModelState.IsValid)
            {
                mascota.Id = _nextId++;
                _mascotas.Add(mascota);
                return RedirectToAction("Index");
            }
            return View(mascota);
        }
    }
}
