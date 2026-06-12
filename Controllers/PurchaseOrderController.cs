using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Individual_project_3_EL.Data;
using Individual_project_3_EL.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Individual_project_3_EL.Controllers
{
    public class PurchaseOrderController : Controller
    {
        private readonly AppDbContext _context;

        public PurchaseOrderController(AppDbContext context)
        {
            _context = context;
        }

        // GET: PurchaseOrder
        // Atbilst sequence diagrammas solim 1-6
        public async Task<IActionResult> Index()
        {
            var orders = await _context.PurchaseOrders.Include(p => p.Supplier).ToListAsync();
            return View(orders);
        }

        // GET: PurchaseOrder/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Suppliers = await _context.Suppliers.ToListAsync();
            ViewBag.Materials = await _context.Materials.ToListAsync();
            return View();
        }

        // POST: PurchaseOrder/Create
        // Atbilst sequence diagrammas solim 7-12 ar secīgo numerāciju 00001-99999
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int supplierId, List<int> materialIds, List<string> quantities, List<string> prices)
        {
            ModelState.Clear();

            if (supplierId == 0)
            {
                ModelState.AddModelError("", "Please select a valid supplier.");
            }

            if (materialIds == null || materialIds.Count == 0)
            {
                ModelState.AddModelError("", "At least one material row must be added.");
            }

            if (ModelState.IsValid)
            {
                var parsedQuantities = new List<decimal>();
                var parsedPrices = new List<decimal>();

                foreach (var qStr in quantities)
                {
                    string sanitized = qStr.Replace(',', '.').Trim();
                    decimal.TryParse(sanitized, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val);
                    parsedQuantities.Add(val <= 0 ? 0.00m : val);
                }

                foreach (var pStr in prices)
                {
                    string sanitized = pStr.Replace(',', '.').Trim();
                    decimal.TryParse(sanitized, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val);
                    parsedPrices.Add(val <= 0 ? 0.00m : val);
                }

                // SECĪGĀS NUMERĀCIJAS APSTRĀDE
                int currentYear = DateTime.Now.Year;
                string prefix = $"PO-{currentYear}-";
                int nextSequenceNumber = 1;

                var lastOrder = await _context.PurchaseOrders
                    .Where(p => p.OrderNumber.StartsWith(prefix))
                    .OrderByDescending(p => p.Id)
                    .FirstOrDefaultAsync();

                if (lastOrder != null)
                {
                    string lastNumberPart = lastOrder.OrderNumber.Substring(lastOrder.OrderNumber.LastIndexOf('-') + 1);
                    if (int.TryParse(lastNumberPart, out int lastSequence))
                    {
                        nextSequenceNumber = lastSequence + 1;
                    }
                }

                string orderNumber = $"{prefix}{nextSequenceNumber.ToString("D5")}";

                var po = new PurchaseOrder
                {
                    OrderNumber = orderNumber,
                    SupplierId = supplierId,
                    Status = "Sagatavošanā",
                    CreatedDate = DateTime.Now,
                    MaterialIdsJson = JsonSerializer.Serialize(materialIds),
                    QuantitiesJson = JsonSerializer.Serialize(parsedQuantities),
                    PricesJson = JsonSerializer.Serialize(parsedPrices)
                };

                _context.PurchaseOrders.Add(po);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Suppliers = await _context.Suppliers.ToListAsync();
            ViewBag.Materials = await _context.Materials.ToListAsync();
            return View();
        }

        // GET: PurchaseOrder/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var po = await _context.PurchaseOrders.FindAsync(id);
            if (po == null || po.Status != "Sagatavošanā")
            {
                return NotFound();
            }

            try
            {
                po.MaterialIds = JsonSerializer.Deserialize<List<int>>(po.MaterialIdsJson) ?? new List<int>();
                po.Quantities = JsonSerializer.Deserialize<List<decimal>>(po.QuantitiesJson) ?? new List<decimal>();
                po.Prices = JsonSerializer.Deserialize<List<decimal>>(po.PricesJson) ?? new List<decimal>();
            }
            catch
            {
                po.MaterialIds = new List<int>();
                po.Quantities = new List<decimal>();
                po.Prices = new List<decimal>();
            }

            ViewBag.Suppliers = await _context.Suppliers.ToListAsync();
            ViewBag.Materials = await _context.Materials.ToListAsync();
            return View(po);
        }

        // POST: PurchaseOrder/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, List<int> materialIds, List<string> quantities, List<string> prices)
        {
            var po = await _context.PurchaseOrders.FindAsync(id);
            if (po == null || po.Status != "Sagatavošanā")
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var parsedQuantities = new List<decimal>();
                var parsedPrices = new List<decimal>();

                foreach (var qStr in quantities)
                {
                    string sanitized = qStr.Replace(',', '.').Trim();
                    decimal.TryParse(sanitized, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val);
                    parsedQuantities.Add(val);
                }

                foreach (var pStr in prices)
                {
                    string sanitized = pStr.Replace(',', '.').Trim();
                    decimal.TryParse(sanitized, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val);
                    parsedPrices.Add(val);
                }

                po.MaterialIdsJson = JsonSerializer.Serialize(materialIds);
                po.QuantitiesJson = JsonSerializer.Serialize(parsedQuantities);
                po.PricesJson = JsonSerializer.Serialize(parsedPrices);

                _context.Update(po);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Suppliers = await _context.Suppliers.ToListAsync();
            ViewBag.Materials = await _context.Materials.ToListAsync();
            return View(po);
        }

        // POST: PurchaseOrder/Approve/5
        // Atbilst sequence diagrammas solim 13-18
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var po = await _context.PurchaseOrders.FindAsync(id);
            if (po != null && po.Status == "Sagatavošanā")
            {
                po.Status = "Apstiprināts";
                _context.Update(po);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: PurchaseOrder/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var po = await _context.PurchaseOrders.FindAsync(id);
            if (po != null)
            {
                _context.PurchaseOrders.Remove(po);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}