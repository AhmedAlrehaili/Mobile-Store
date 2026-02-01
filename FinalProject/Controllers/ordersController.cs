using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FinalProject.Data;
using FinalProject.Models;
using System.Text.Json;

namespace FinalProject.Controllers
{
    public class ordersController : Controller
    {
        private readonly FinalProjectContext _context;

        public ordersController(FinalProjectContext context)
        {
            _context = context;
        }

        // GET: orders

        public async Task<IActionResult> CatalogueBuy()
        {
            HttpContext.Session.LoadAsync();
            string role = HttpContext.Session.GetString("Role");

            if (role != "customer")
            {
                return RedirectToAction("login", "useraccounts");
            }
            return View(await _context.items.ToListAsync());
        }

        public async Task<IActionResult> itemBuyDetail(int? id)
        {
            HttpContext.Session.LoadAsync();
            string role = HttpContext.Session.GetString("Role");

            if (role != "customer")
            {
                return RedirectToAction("login", "useraccounts");
            }
            var items = await _context.items.FindAsync(id);
            return View(items);
        }
        //--
        List<buyitems> Bbks = new List<buyitems>();

        [HttpPost]
        public async Task<IActionResult> cartadd(int Id, int quantity)
        {
            await HttpContext.Session.LoadAsync();
            var sessionString = HttpContext.Session.GetString("Cart");
            if (sessionString != null)
            {
                Bbks = JsonSerializer.Deserialize<List<buyitems>>(sessionString);
            }

            var item = await _context.items.FindAsync(Id);
            if (item == null)
            {
                ViewData["Error"] = "Item not found.";
                return View("itemBuyDetail", item);
            }

            if (quantity <= 0)
            {
                ViewData["Error"] = "Quantity must be at least 1.";
                return View("itemBuyDetail", item);
            }

            if (quantity > item.quantity)
            {
                ViewData["Error"] = "Requested quantity exceeds available stock.";
                return View("itemBuyDetail", item);
            }

            // Apply discount if available
            decimal price = item.price;
            if (!string.IsNullOrEmpty(item.discount) && item.discount.ToLower() == "yes")
            {
                price *= 0.9M; // 10% off
            }

            // Check if item already exists in cart
            var existing = Bbks.FirstOrDefault(b => b.name == item.name);
            if (existing != null)
            {
                existing.quant += quantity; // increase quantity
                existing.Price = price; // update price if discount changed
            }
            else
            {
                Bbks.Add(new buyitems
                {
                    name = item.name,
                    Price = price,
                    quant = quantity
                });
            }

            // Save cart in session
            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(Bbks));

            TempData["Message"] = $"{item.name} added to cart!";
            return RedirectToAction("CartBuy"); // go back to catalog to continue shopping
        }


        public IActionResult CartBuy()
        {
            var sessionString = HttpContext.Session.GetString("Cart");
            List<buyitems> cart = new List<buyitems>();
            if (sessionString != null)
            {
                cart = JsonSerializer.Deserialize<List<buyitems>>(sessionString);
            }
            return View(cart);
        }


        public async Task<IActionResult> Buy()
        {
            await HttpContext.Session.LoadAsync();

            // 1️⃣ Get cart from session
            var sessionString = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(sessionString))
            {
                TempData["Message"] = "Your cart is empty.";
                return RedirectToAction("CartBuy");
            }

            var Bbks = JsonSerializer.Deserialize<List<buyitems>>(sessionString);

            // 2️⃣ Get customer name from session
            string custName = HttpContext.Session.GetString("Name");
            if (string.IsNullOrEmpty(custName))
            {
                return RedirectToAction("login", "useraccounts");
            }

            // 3️⃣ Create new order
            orders newOrder = new orders
            {
                custname = custName,
                orderdate = DateTime.Today,
                total = 0
            };
            _context.orders.Add(newOrder);
            await _context.SaveChangesAsync();

            decimal totalAmount = 0M;

            // 4️⃣ Process each item in the cart
            foreach (var bk in Bbks)
            {
                // Find item by name (because bk.name is string)
                var item = await _context.items.FirstOrDefaultAsync(i => i.name == bk.name);

                if (item == null)
                    continue; // skip if item not found

                if (bk.quant > item.quantity)
                    continue; // skip if requested quantity exceeds stock

                // Add order line
                phoneorderline line = new phoneorderline
                {
                    orderid = newOrder.Id,
                    itemname = item.name,
                    itemquant = bk.quant,
                    itemprice = bk.Price
                };
                _context.phoneorderline.Add(line);

                // Update stock
                item.quantity -= bk.quant;
                _context.items.Update(item);

                // Add to total
                totalAmount += bk.Price * bk.quant;
            }

            // 5️⃣ Update total
            newOrder.total = (int)totalAmount;
            _context.orders.Update(newOrder);

            // 6️⃣ Save all changes
            await _context.SaveChangesAsync();

            // 7️⃣ Clear cart
            Bbks.Clear();
            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(Bbks));

            TempData["Message"] = "Thank you! Your order has been placed.";
            return RedirectToAction("MyOrder");
        }


        public async Task<IActionResult> MyOrder()
        {
            string custName = HttpContext.Session.GetString("Name");
            if (string.IsNullOrEmpty(custName))
            {
                return RedirectToAction("login", "useraccounts");
            }

            var ordersList = await _context.orders
                .Where(o => o.custname == custName)
                .OrderByDescending(o => o.orderdate)
                .ToListAsync();

            return View(ordersList);
        }


        public async Task<IActionResult> phoneorderline(int? orid)
        {
            var buybk = await _context.phoneorderline.FromSqlRaw("SELECT * FROM phoneorderline where orderid = '" + orid + "'  ").ToListAsync();
            return View(buybk);
        }


        public async Task<IActionResult> ordersdetail(int? id, string custname)
        {
            Dictionary<int, List<phoneorderline>> allItems = new();

            List<orders> ordersList;

            if (id != null)
            {
                // Customer or admin clicked on a single order by order ID
                var order = await _context.orders.FirstOrDefaultAsync(o => o.Id == id);
                if (order == null)
                    return NotFound();

                // Get items for this order
                var items = await _context.phoneorderline
                    .Where(l => l.orderid == order.Id)
                    .ToListAsync();

                allItems[order.Id] = items;
                ordersList = new List<orders> { order };
            }
            else if (!string.IsNullOrEmpty(custname))
            {
                // Admin clicked to view all orders of a customer
                ordersList = await _context.orders
                    .Where(o => o.custname == custname)
                    .OrderByDescending(o => o.orderdate)
                    .ToListAsync();

                foreach (var order in ordersList)
                {
                    var items = await _context.phoneorderline
                        .Where(l => l.orderid == order.Id)
                        .ToListAsync();

                    allItems[order.Id] = items;
                }
            }
            else
            {
                // Neither ID nor custname passed
                return BadRequest();
            }
            // Store the previous page URL
            ViewData["ReturnUrl"] = Request.Headers["Referer"].ToString();

            ViewBag.OrderItems = allItems;
            return View(ordersList);
        }



        public async Task<IActionResult> Index()
        {
            await HttpContext.Session.LoadAsync();
            string role = HttpContext.Session.GetString("Role");

            if (role != "admin")
            {
                return RedirectToAction("login", "useraccounts");
            }
            var orItems = await _context.report.FromSqlRaw("SELECT custname, SUM(total) as total FROM orders GROUP BY custname ").ToListAsync();
            return View(orItems);
        }

        // GET: orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orders = await _context.orders
                .FirstOrDefaultAsync(m => m.Id == id);
            if (orders == null)
            {
                return NotFound();
            }

            return View(orders);
        }

        // GET: orders/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: orders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,custname,orderdate,total")] orders orders)
        {
            if (ModelState.IsValid)
            {
                _context.Add(orders);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(orders);
        }

        // GET: orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orders = await _context.orders.FindAsync(id);
            if (orders == null)
            {
                return NotFound();
            }
            return View(orders);
        }

        // POST: orders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,custname,orderdate,total")] orders orders)
        {
            if (id != orders.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(orders);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ordersExists(orders.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(orders);
        }

        // GET: orders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orders = await _context.orders
                .FirstOrDefaultAsync(m => m.Id == id);
            if (orders == null)
            {
                return NotFound();
            }

            return View(orders);
        }

        // POST: orders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var orders = await _context.orders.FindAsync(id);
            if (orders != null)
            {
                _context.orders.Remove(orders);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ordersExists(int id)
        {
            return _context.orders.Any(e => e.Id == id);
        }
    }
}
