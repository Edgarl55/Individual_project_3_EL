using Microsoft.AspNetCore.Mvc;
using Individual_project_3_EL.Data;
using Individual_project_3_EL.Models;
using System.Linq;

namespace Individual_project_3_EL.Controllers
{
    public class MaterialController : Controller
    {
        private readonly AppDbContext _context;

        public MaterialController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var materials = _context.Materials.ToList();
            return View(materials);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Material material)
        {
            if (_context.Materials.Any(m => m.Code == material.Code))
            {
                ModelState.AddModelError("Code", "Material with this code already exists!");
            }

            if (ModelState.IsValid)
            {
                _context.Materials.Add(material);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(material);
        }

        // --- EDIT UN DELETE ---

        public IActionResult Edit(int id)
        {
            var material = _context.Materials.Find(id);
            if (material == null) return NotFound();
            return View(material);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Material material)
        {
            
            if (_context.Materials.Any(m => m.Code == material.Code && m.Id != material.Id))
            {
                ModelState.AddModelError("Code", "Material with this code already exists!");
            }

            if (ModelState.IsValid)
            {
                _context.Materials.Update(material);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(material);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var material = _context.Materials.Find(id);
            if (material != null)
            {
                _context.Materials.Remove(material);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}