using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Individual_project_3_EL.Data;
using Individual_project_3_EL.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

namespace Individual_project_3_EL.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Order
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders.Include(o => o.Client).ToListAsync();
            return View(orders);
        }

        // GET: Order/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Clients = await _context.Clients.ToListAsync();
            return View();
        }

        // POST: Order/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Order order, int clientId, List<string> modelNames, List<string> colors, List<string> sizes, List<int> quantities, List<string> prices)
        {
            // Pilnībā attīrām automātisko validāciju, lai novērstu konfliktus ar JSON laukiem un objektiem
            ModelState.Clear();

            var client = await _context.Clients.FindAsync(clientId);
            if (client == null)
            {
                ModelState.AddModelError("Client", "Selected client not found.");
            }

            if (ModelState.IsValid)
            {
                order.ClientId = clientId;
                order.Client = client!;
                order.Status = "Draft";
                order.OrderDate = DateTime.Now;

                // Apstrādājam cenas (aizvietojam komatus ar punktiem priekš InvariantCulture)
                var parsedPrices = new List<decimal>();
                foreach (var priceStr in prices)
                {
                    string sanitizedPrice = priceStr.Replace(',', '.').Trim();
                    if (decimal.TryParse(sanitizedPrice, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal validPrice))
                    {
                        parsedPrices.Add(validPrice);
                    }
                    else
                    {
                        parsedPrices.Add(0.00m);
                    }
                }

                order.ModelNames = modelNames;
                order.Colors = colors;
                order.Sizes = sizes;
                order.Quantities = quantities;
                order.Prices = parsedPrices;

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clients = await _context.Clients.ToListAsync();
            return View(order);
        }

        // GET: Order/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var order = await _context.Orders.Include(o => o.Client).FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            if (order.Status != "Draft")
            {
                return BadRequest("Only draft orders can be edited.");
            }

            ViewBag.Clients = await _context.Clients.ToListAsync();
            return View(order);
        }

        // POST: Order/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Order order, int clientId, List<string> modelNames, List<string> colors, List<string> sizes, List<int> quantities, List<string> prices)
        {
            if (id != order.Id)
            {
                return NotFound();
            }

            ModelState.Clear();

            var existingOrder = await _context.Orders.Include(o => o.Client).FirstOrDefaultAsync(o => o.Id == id);
            if (existingOrder == null)
            {
                return NotFound();
            }

            if (existingOrder.Status != "Draft")
            {
                return BadRequest("Only draft orders can be edited.");
            }

            var client = await _context.Clients.FindAsync(clientId);
            if (client == null)
            {
                ModelState.AddModelError("Client", "Selected client not found.");
            }

            if (ModelState.IsValid)
            {
                existingOrder.OrderNumber = order.OrderNumber;
                existingOrder.ClientId = clientId;
                existingOrder.Client = client!;

                var parsedPrices = new List<decimal>();
                foreach (var priceStr in prices)
                {
                    string sanitizedPrice = priceStr.Replace(',', '.').Trim();
                    if (decimal.TryParse(sanitizedPrice, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal validPrice))
                    {
                        parsedPrices.Add(validPrice);
                    }
                    else
                    {
                        parsedPrices.Add(0.00m);
                    }
                }

                existingOrder.ModelNames = modelNames;
                existingOrder.Colors = colors;
                existingOrder.Sizes = sizes;
                existingOrder.Quantities = quantities;
                existingOrder.Prices = parsedPrices;

                _context.Update(existingOrder);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Clients = await _context.Clients.ToListAsync();
            return View(order);
        }

        // POST: Order/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            order.Status = "Approved";
            _context.Update(order);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST: Order/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}