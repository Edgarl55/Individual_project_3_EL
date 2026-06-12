using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Individual_project_3_EL.Data;
using Individual_project_3_EL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Globalization;

namespace Individual_project_3_EL.Controllers
{
    public class MatNoliktavaController : Controller
    {
        private readonly AppDbContext _context;

        public MatNoliktavaController(AppDbContext context)
        {
            _context = context;
        }

        // Iteration 3: Open Warehouse Dashboard
        public async Task<IActionResult> Index()
        {
            var stocks = await _context.MaterialStocks.Include(s => s.Material).ToListAsync();

            ViewBag.PendingPurchaseOrders = await _context.PurchaseOrders.Where(p => p.Status == "Apstiprināts").ToListAsync();
            ViewBag.PendingBoms = await _context.Boms.Where(b => b.Status == "Approved").ToListAsync();

            return View(stocks);
        }

        // Load items from selected Purchase Order
        [HttpGet]
        public async Task<IActionResult> LoadPurchaseOrder(int id)
        {
            var po = await _context.PurchaseOrders.FindAsync(id);
            if (po == null || po.Status != "Apstiprināts")
            {
                TempData["Error"] = "Selected Purchase Order is not active!";
                return RedirectToAction(nameof(Index));
            }

            var materialIds = JsonSerializer.Deserialize<List<int>>(po.MaterialIdsJson) ?? new List<int>();
            var quantities = JsonSerializer.Deserialize<List<decimal>>(po.QuantitiesJson) ?? new List<decimal>();
            var materials = await _context.Materials.Where(m => materialIds.Contains(m.Id)).ToListAsync();

            var items = new List<Tuple<Material, decimal>>();
            for (int i = 0; i < materialIds.Count; i++)
            {
                var mat = materials.FirstOrDefault(m => m.Id == materialIds[i]);
                if (mat != null)
                {
                    items.Add(new Tuple<Material, decimal>(mat, quantities[i]));
                }
            }

            ViewBag.PurchaseOrderId = po.Id;
            ViewBag.OrderNumber = po.OrderNumber;

            return View("ConfirmReceipt", items);
        }

        // Save received goods into stock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CommitReceipt(int poId, List<int> materialIds, List<string> actualQuantities)
        {
            var po = await _context.PurchaseOrders.FindAsync(poId);
            if (po == null) return NotFound();

            for (int i = 0; i < materialIds.Count; i++)
            {
                int matId = materialIds[i];
                string qtyStr = actualQuantities[i].Replace(",", ".");
                decimal qty = decimal.Parse(qtyStr, CultureInfo.InvariantCulture);

                var stock = await _context.MaterialStocks.FirstOrDefaultAsync(s => s.MaterialId == matId);
                if (stock == null)
                {
                    stock = new MaterialStock { MaterialId = matId, CurrentBalance = 0 };
                    _context.MaterialStocks.Add(stock);
                }
                stock.CurrentBalance += qty;
            }

            po.Status = "Izpildīts";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Load active material specification (BOM) with Single Norm, Total Qty and Total Norm calculation
        [HttpGet]
        public async Task<IActionResult> LoadBom(int id)
        {
            var bom = await _context.Boms.FindAsync(id);
            if (bom == null || bom.Status != "Approved")
            {
                TempData["Error"] = "Selected production order is not active!";
                return RedirectToAction(nameof(Index));
            }

            // Find the linked Client Order to find the total product order quantity
            var order = await _context.Orders.FindAsync(bom.OrderId);
            int productQuantity = 1; // Default fallback

            if (order != null)
            {
                var modelNames = JsonSerializer.Deserialize<List<string>>(order.ModelNamesJson) ?? new List<string>();
                var orderQuantities = JsonSerializer.Deserialize<List<int>>(order.QuantitiesJson) ?? new List<int>();

                int index = modelNames.IndexOf(bom.ModelName);
                if (index >= 0 && index < orderQuantities.Count)
                {
                    productQuantity = orderQuantities[index]; // Found the actual amount of garments ordered
                }
            }

            var materialIds = JsonSerializer.Deserialize<List<int>>(bom.MaterialIdsJson) ?? new List<int>();
            var normsPerPiece = JsonSerializer.Deserialize<List<decimal>>(bom.ConsumptionNormsJson) ?? new List<decimal>();
            var materials = await _context.Materials.Where(m => materialIds.Contains(m.Id)).ToListAsync();

            // Sapārojam datus Tuple struktūrā: Item1=Material, Item2=NormPerPiece, Item3=TotalTheoreticalNorm
            var items = new List<Tuple<Material, decimal, decimal>>();
            for (int i = 0; i < materialIds.Count; i++)
            {
                var mat = materials.FirstOrDefault(m => m.Id == materialIds[i]);
                if (mat != null)
                {
                    decimal totalNorm = normsPerPiece[i] * productQuantity; // Reizinājums ar daudzumu
                    items.Add(new Tuple<Material, decimal, decimal>(mat, normsPerPiece[i], totalNorm));
                }
            }

            ViewBag.BomId = bom.Id;
            ViewBag.OrderId = bom.OrderId;
            ViewBag.ModelName = bom.ModelName;
            ViewBag.ProductQuantity = productQuantity;

            return View("ConfirmIssue", items);
        }

        // Issue materials and close BOM specification so it disappears from the dashboard
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CommitIssue(int bomId, List<int> materialIds, List<string> faktiskiePatēriņi)
        {
            var bom = await _context.Boms.FindAsync(bomId);
            if (bom == null) return NotFound();

            List<decimal> parsedConsumption = new List<decimal>();

            // 1. Validation check for all positions first (Exception Flow E-1)
            for (int i = 0; i < materialIds.Count; i++)
            {
                int matId = materialIds[i];
                string inputStr = faktiskiePatēriņi[i].Replace(",", ".");
                decimal patēriņš = decimal.Parse(inputStr, CultureInfo.InvariantCulture);
                parsedConsumption.Add(patēriņš);

                var stock = await _context.MaterialStocks.FirstOrDefaultAsync(s => s.MaterialId == matId);
                if (stock == null || stock.CurrentBalance < patēriņš)
                {
                    TempData["Error"] = "Error E-1: Insufficient material stock balance! Action cancelled.";
                    return RedirectToAction(nameof(Index));
                }
            }

            // 2. Perform inventory deduction if all checks passed
            for (int i = 0; i < materialIds.Count; i++)
            {
                int matId = materialIds[i];
                var stock = await _context.MaterialStocks.FirstAsync(s => s.MaterialId == matId);
                stock.CurrentBalance -= parsedConsumption[i];
            }

            // Close the specification by changing status so it disappears from index approved list
            bom.Status = "Issued";

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}