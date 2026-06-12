using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Individual_project_3_EL.Data;
using Individual_project_3_EL.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Threading.Tasks;

namespace Individual_project_3_EL.Controllers
{
    public class BomController : Controller
    {
        private readonly AppDbContext _context;

        public BomController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Bom
        // Atbilst sequence diagrammas solim 1-6
        public async Task<IActionResult> Index()
        {
            var boms = await _context.Boms.ToListAsync();
            return View(boms);
        }

        // GET: Bom/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Materials = await _context.Materials.ToListAsync();
            ViewBag.Orders = await _context.Orders.Include(o => o.Client).ToListAsync();
            return View();
        }

        // POST: Bom/Create
        // Atbilst sequence diagrammas solim 7-12
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int orderId, string modelName, List<int> materialIds, List<string> consumptionNorms)
        {
            ModelState.Clear();

            if (orderId == 0 || string.IsNullOrEmpty(modelName))
            {
                ModelState.AddModelError("", "Please select a valid order and garment model.");
            }

            if (materialIds == null || materialIds.Count == 0)
            {
                ModelState.AddModelError("", "At least one material norm must be added.");
            }

            if (ModelState.IsValid)
            {
                var materialNames = new List<string>();
                var parsedNorms = new List<decimal>();

                foreach (var id in materialIds!)
                {
                    var mat = await _context.Materials.FindAsync(id);
                    materialNames.Add(mat != null ? mat.Name : "Unknown");
                }

                foreach (var normStr in consumptionNorms)
                {
                    string sanitized = normStr.Replace(',', '.').Trim();
                    if (decimal.TryParse(sanitized, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal validNorm))
                    {
                        parsedNorms.Add(validNorm);
                    }
                    else
                    {
                        parsedNorms.Add(0.00m); // E-1 validācijas kļūdas apiešana
                    }
                }

                var bom = new Bom
                {
                    OrderId = orderId,
                    ModelName = modelName,
                    Status = "Draft",
                    CreatedDate = DateTime.Now,
                    MaterialIdsJson = JsonSerializer.Serialize(materialIds),
                    MaterialNamesJson = JsonSerializer.Serialize(materialNames),
                    ConsumptionNormsJson = JsonSerializer.Serialize(parsedNorms)
                };

                _context.Boms.Add(bom);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Materials = await _context.Materials.ToListAsync();
            ViewBag.Orders = await _context.Orders.Include(o => o.Client).ToListAsync();
            return View();
        }

        // GET: Bom/Edit/5
        // Atbilst alternatīvajai plūsmai A-1
        public async Task<IActionResult> Edit(int id)
        {
            var bom = await _context.Boms.FindAsync(id);
            if (bom == null || bom.Status != "Draft")
            {
                return NotFound();
            }

            try
            {
                bom.MaterialIds = JsonSerializer.Deserialize<List<int>>(bom.MaterialIdsJson) ?? new List<int>();
                bom.ConsumptionNorms = JsonSerializer.Deserialize<List<decimal>>(bom.ConsumptionNormsJson) ?? new List<decimal>();
            }
            catch
            {
                bom.MaterialIds = new List<int>();
                bom.ConsumptionNorms = new List<decimal>();
            }

            ViewBag.Materials = await _context.Materials.ToListAsync();
            return View(bom);
        }

        // POST: Bom/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, List<int> materialIds, List<string> consumptionNorms)
        {
            var bom = await _context.Boms.FindAsync(id);
            if (bom == null || bom.Status != "Draft")
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var materialNames = new List<string>();
                var parsedNorms = new List<decimal>();

                foreach (var matId in materialIds!)
                {
                    var mat = await _context.Materials.FindAsync(matId);
                    materialNames.Add(mat != null ? mat.Name : "Unknown");
                }

                foreach (var normStr in consumptionNorms)
                {
                    string sanitized = normStr.Replace(',', '.').Trim();
                    if (decimal.TryParse(sanitized, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal validNorm))
                    {
                        parsedNorms.Add(validNorm);
                    }
                    else
                    {
                        parsedNorms.Add(0.00m);
                    }
                }

                bom.MaterialIdsJson = JsonSerializer.Serialize(materialIds);
                bom.MaterialNamesJson = JsonSerializer.Serialize(materialNames);
                bom.ConsumptionNormsJson = JsonSerializer.Serialize(parsedNorms);

                _context.Update(bom);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Materials = await _context.Materials.ToListAsync();
            return View(bom);
        }

        // POST: Bom/Approve/5
        // Atbilst sequence diagrammas solim 13-18
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var bom = await _context.Boms.FindAsync(id);
            if (bom != null)
            {
                bom.Status = "Approved";
                _context.Update(bom);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Bom/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var bom = await _context.Boms.FindAsync(id);
            if (bom != null)
            {
                _context.Boms.Remove(bom);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}