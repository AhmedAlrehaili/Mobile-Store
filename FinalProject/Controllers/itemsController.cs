using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalProject.Data;
using FinalProject.Models;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;

namespace FinalProject.Controllers
{
    public class itemsController : Controller
    {
        private readonly FinalProjectContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public itemsController(FinalProjectContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: items/ListByCategory
        public async Task<IActionResult> ListByCategory()
        {
            await HttpContext.Session.LoadAsync();
            string role = HttpContext.Session.GetString("Role");

            if (role != "admin")
            {
                return RedirectToAction("login", "useraccounts");
            }
            var itemsList = await _context.items
                                          .OrderBy(i => i.category)
                                          .ToListAsync();
            return View(itemsList);
        }


        // GET: items
        public async Task<IActionResult> Index()
        {
            await HttpContext.Session.LoadAsync();
            string role = HttpContext.Session.GetString("Role");

            if (role != "admin")
            {
                return RedirectToAction("login", "useraccounts");
            }
            return View(await _context.items.ToListAsync());

        }

        // GET: items/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var items = await _context.items.FirstOrDefaultAsync(m => m.Id == id);
            if (items == null)
                return NotFound();

            // Store the previous page URL
            ViewData["ReturnUrl"] = Request.Headers["Referer"].ToString();

            return View(items);
        }


        // GET: items/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: items/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormFile file, [Bind("name,description,price,discount,category,quantity")] items items)
        {
            if (file != null)
            {
                string filename = file.FileName;
                string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images"));
                using (var filestream = new FileStream(Path.Combine(path, filename), FileMode.Create))
                {
                    await file.CopyToAsync(filestream);
                }

                items.imgfile = filename;
            }

            _context.Add(items);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> dash()
        {
            await HttpContext.Session.LoadAsync();
            string role = HttpContext.Session.GetString("Role");

            if (role != "admin")
            {
                return RedirectToAction("login", "useraccounts");
            }

            // Count items by category for pie chart
            ViewData["d1"] = await _context.items.CountAsync(i => i.category == 1);
            ViewData["d2"] = await _context.items.CountAsync(i => i.category == 2);

            // Total items
            ViewData["totalItems"] = await _context.items.CountAsync();

            // Total ordered quantity (sum of all order lines)
            ViewData["totalOrdersQty"] = await _context.phoneorderline.SumAsync(o => o.itemquant);

            // Pass all items to the view for cards
            var allItems = await _context.items.ToListAsync();
            return View(allItems); // THIS IS THE FIX
        }







        // GET: items/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var item = await _context.items.FindAsync(id);
            if (item == null) return NotFound();

            return View(item);
        }

        // POST: items/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(IFormFile file, [Bind("name,description,price,discount,category,quantity")] items item, int id)
        {
            var existingItem = await _context.items.FindAsync(id);
            if (existingItem == null) return NotFound();

            existingItem.name = item.name;
            existingItem.description = item.description;
            existingItem.price = item.price;
            existingItem.discount = item.discount;
            existingItem.category = item.category;
            existingItem.quantity = item.quantity;

            if (file != null && file.Length > 0)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                string uniqueFileName = Path.GetFileName(file.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Delete old image if exists
                if (!string.IsNullOrEmpty(existingItem.imgfile))
                {
                    string oldFile = Path.Combine(uploadsFolder, existingItem.imgfile);
                    if (System.IO.File.Exists(oldFile)) System.IO.File.Delete(oldFile);
                }

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }

                existingItem.imgfile = uniqueFileName;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: items/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var items = await _context.items.FirstOrDefaultAsync(m => m.Id == id);
            if (items == null) return NotFound();

            return View(items);
        }

        // POST: items/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var items = await _context.items.FindAsync(id);
            if (items != null)
            {
                if (!string.IsNullOrEmpty(items.imgfile))
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    string filePath = Path.Combine(uploadsFolder, items.imgfile);
                    if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
                }

                _context.items.Remove(items);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool itemsExists(int id)
        {
            return _context.items.Any(e => e.Id == id);
        }
    }



}
