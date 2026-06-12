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
    public class GatNoliktavaController : Controller
    {
        private readonly AppDbContext _context;

        public GatNoliktavaController(AppDbContext context)
        {
            _context = context;
        }

        // Use Case Step 1: Open Finished Goods Dashboard and view active stock balances
        public async Task<IActionResult> Index()
        {
            // FIX: Records where available physical stock is 0 will now automatically disappear from the list
            var stocks = await _context.FinishedGoodStocks
                .Include(s => s.Order)
                .Where(s => s.InStockQuantity > 0)
                .ToListAsync();

            // Fetching orders where Status is exactly "Draft" so pending records appear
            ViewBag.ActiveOrders = await _context.Orders
                .Include(o => o.Client)
                .Where(o => o.Status == "Draft")
                .ToListAsync();

            return View(stocks);
        }

        // Use Case Step 2 & 3: Select active order and load garment data with remaining calculation
        [HttpGet]
        public async Task<IActionResult> LoadOrder(int id)
        {
            var order = await _context.Orders.Include(o => o.Client).FirstOrDefaultAsync(o => o.Id == id);
            if (order == null || order.Status != "Draft")
            {
                TempData["Error"] = "Selected active client order was not found!";
                return RedirectToAction(nameof(Index));
            }

            var modelNames = JsonSerializer.Deserialize<List<string>>(order.ModelNamesJson) ?? new List<string>();
            var quantities = JsonSerializer.Deserialize<List<int>>(order.QuantitiesJson) ?? new List<int>();

            // Tuple structure: Item1 = Model Name, Item2 = Ordered Qty, Item3 = Remaining Qty to produce
            var items = new List<Tuple<string, int, int>>();

            for (int i = 0; i < modelNames.Count; i++)
            {
                string modelName = modelNames[i];
                int orderedQty = quantities[i];

                int alreadyProduced = await _context.FinishedGoodStocks
                    .Where(s => s.OrderId == id && s.ModelName == modelName)
                    .SumAsync(s => s.InStockQuantity + s.ShippedQuantity);

                int remainingQty = orderedQty - alreadyProduced;
                if (remainingQty < 0) remainingQty = 0;

                items.Add(new Tuple<string, int, int>(modelName, orderedQty, remainingQty));
            }

            ViewBag.OrderId = order.Id;
            ViewBag.ClientName = order.Client?.Name ?? "Unknown";

            return View("ConfirmFinishedReceipt", items);
        }

        // Use Case Step 4: Book produced garments from workshop into finished goods stock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CommitFinishedReceipt(int orderId, List<string> modelNames, List<string> producedQuantities)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return NotFound();

            for (int i = 0; i < modelNames.Count; i++)
            {
                string modelName = modelNames[i];
                string qtyStr = producedQuantities[i].Replace(",", ".");
                int qty = (int)decimal.Parse(qtyStr, CultureInfo.InvariantCulture);

                if (qty <= 0) continue;

                var stock = await _context.FinishedGoodStocks
                    .FirstOrDefaultAsync(s => s.OrderId == orderId && s.ModelName == modelName);

                if (stock == null)
                {
                    stock = new FinishedGoodStock
                    {
                        OrderId = orderId,
                        ModelName = modelName,
                        InStockQuantity = 0,
                        ShippedQuantity = 0
                    };
                    _context.FinishedGoodStocks.Add(stock);
                }

                stock.InStockQuantity += qty;
            }

            await _context.SaveChangesAsync();

            // Control check for partial production acceptance
            var orderedQuantities = JsonSerializer.Deserialize<List<int>>(order.QuantitiesJson) ?? new List<int>();
            int totalOrderedVolume = orderedQuantities.Sum();

            int totalProducedSoFar = await _context.FinishedGoodStocks
                .Where(s => s.OrderId == orderId)
                .SumAsync(s => s.InStockQuantity + s.ShippedQuantity);

            if (totalProducedSoFar >= totalOrderedVolume)
            {
                order.Status = "Completed";
            }
            else
            {
                order.Status = "Draft";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Alternative Flow A-1 & Exception Flow E-1: Ship specific item quantities to the client
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AtkrautKlientam(int stockId, string atkraušanasSkaits)
        {
            var stock = await _context.FinishedGoodStocks.Include(s => s.Order).FirstOrDefaultAsync(s => s.Id == stockId);
            if (stock == null) return NotFound();

            string inputStr = atkraušanasSkaits.Replace(",", ".");
            int shipQty = (int)decimal.Parse(inputStr, CultureInfo.InvariantCulture);

            if (stock.InStockQuantity < shipQty || shipQty <= 0)
            {
                TempData["Error"] = "Error E-1: Shipment quantity exceeds available physical stock!";
                return RedirectToAction(nameof(Index));
            }

            stock.InStockQuantity -= shipQty;
            stock.ShippedQuantity += shipQty;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}