using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using FinalProject.Data;
using FinalProject.Models;
using Microsoft.Data.SqlClient;
using System.Net.Mail;
using Microsoft.CodeAnalysis.Scripting;
using System.Security.Cryptography;
using System.Text;

namespace FinalProject.Controllers
{
    public class useraccountsController : Controller
    {
        private readonly FinalProjectContext _context;

        public useraccountsController(FinalProjectContext context)
        {
            _context = context;
        }

        // customer home //
        public async Task<IActionResult> customerHome()
        {
            HttpContext.Session.LoadAsync();
            string ss = HttpContext.Session.GetString("Role");
            if (ss == "customer")
            {
                ViewData["name"] = HttpContext.Session.GetString("Name");
                var discount = await _context.items
                    .Where(b => b.discount == "yes")
                    .ToListAsync();

                return View(discount);
            }
            else
                return RedirectToAction("login", "useraccounts");
        }



        //login


        public IActionResult login()
        {
            if (!HttpContext.Request.Cookies.ContainsKey("Name"))
                return View();
            else
            {
                string na = HttpContext.Request.Cookies["Name"].ToString();
                string ro = HttpContext.Request.Cookies["Role"].ToString();
                HttpContext.Session.SetString("Name", na);
                HttpContext.Session.SetString("Role", ro);
                if (ro == "customer")
                    return RedirectToAction(nameof(customerHome));
                else
                    return RedirectToAction("adminhome", "useraccounts");
            }
        }




        [HttpPost, ActionName("login")]
        public async Task<IActionResult> login(string na, string pa, string auto)
        {
            var user = await _context.useraccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.name == na && u.pass == pa);

            if (user == null)
            {
                ViewData["Message"] = "Wrong username or password";
                return View();
            }

            HttpContext.Session.SetString("userid", user.Id.ToString());
            HttpContext.Session.SetString("Name", user.name);
            HttpContext.Session.SetString("Role", user.role);

            if (auto == "on")
            {
                HttpContext.Response.Cookies.Append("Name", user.name);
                HttpContext.Response.Cookies.Append("Role", user.role);
            }

            if (user.role == "admin")
                return RedirectToAction("adminhome", "useraccounts");

            return RedirectToAction("customerHome", "useraccounts");
        }




        // adminhome

        public async Task<IActionResult> adminhome()
        {
            await HttpContext.Session.LoadAsync();
            string ss = HttpContext.Session.GetString("Role");
            if (ss == "admin")
            {
                ViewData["name"] = HttpContext.Session.GetString("Name");
                return View();
            }
            else
                return RedirectToAction("login", "useraccounts");
        }


        // GET: useraccounts
        public async Task<IActionResult> Index()
        {
            HttpContext.Session.LoadAsync();
            string role = HttpContext.Session.GetString("Role");

            if (role != "admin")
            {
                return RedirectToAction("login", "useraccounts");
            }

            return View(await _context.useraccounts.ToListAsync());
        }







        // GET: useraccounts/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var useraccounts = await _context.useraccounts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (useraccounts == null)
            {
                return NotFound();
            }

            return View(useraccounts);
        }

        // GET: useraccounts/Create
        public IActionResult Create()
        {
            return View();
        }



        // GET: AddAdmin
        public IActionResult AddAdmin()
        {
            HttpContext.Session.LoadAsync();
            string role = HttpContext.Session.GetString("Role");

            if (role != "admin")
                return RedirectToAction("Login");

            return View();
        }

        // POST: AddAdmin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAdmin(string name, string pass, string confirmPass)
        {
            await HttpContext.Session.LoadAsync();
            string role = HttpContext.Session.GetString("Role");

            if (role != "admin")
                return RedirectToAction("Login");

            if (pass != confirmPass)
            {
                ViewData["Message"] = "Passwords do not match.";
                return View();
            }

            bool userExists = await _context.useraccounts.AnyAsync(u => u.name == name);
            if (userExists)
            {
                ViewData["Message"] = "Username already exists.";
                return View();
            }

            useraccounts admin = new useraccounts
            {
                name = name,
                pass = pass,  // plain-text password
                role = "admin"
            };

            _context.useraccounts.Add(admin);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index"); // go to user list
        }


        // Email

        public IActionResult email()
        {
            HttpContext.Session.LoadAsync();
            string role = HttpContext.Session.GetString("Role");
            if (role != "admin")
            {
                return RedirectToAction("login", "useraccounts");
            }
            return View();
        }


        [HttpPost, ActionName("email")]
        [ValidateAntiForgeryToken]
        public IActionResult email(string address, string subject, string body)
        {
            HttpContext.Session.LoadAsync();
            string role = HttpContext.Session.GetString("Role");

            if (role != "admin")
            {
                return RedirectToAction("login", "UsersAccounts");
            }

            SmtpClient smtpServer = new SmtpClient("smtp.gmail.com");
            var mail = new MailMessage();
            mail.From = new MailAddress("sloopB333@gmail.com");
            mail.To.Add(address); // receiver email address
            mail.Subject = subject;
            mail.IsBodyHtml = true;
            mail.Body = body;
            smtpServer.Port = 587;
            smtpServer.UseDefaultCredentials = false;
            smtpServer.Credentials = new System.Net.NetworkCredential(
    "sloopB333@gmail.com", "pmog katx stoc lefg");

            smtpServer.EnableSsl = true;
            smtpServer.Send(mail);

            ViewBag.message = "Email sent successfully!";

            return View();

        }



        public IActionResult Users_search()
        {
            HttpContext.Session.LoadAsync();
            string role = HttpContext.Session.GetString("Role");

            if (role != "admin")
            {
                return RedirectToAction("login", "useraccounts");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Users_search(string name)
        {
            await HttpContext.Session.LoadAsync();
            string role = HttpContext.Session.GetString("Role");

            if (role != "admin")
            {
                return RedirectToAction("login", "useraccounts");
            }

            var user = await _context.useraccounts
                .FirstOrDefaultAsync(u => u.name == name);

            return View(user);
        }



        [HttpGet]
        public IActionResult GetNamesByRole(string role)
        {
            var names = _context.useraccounts
                .Where(u => u.role == role)
                .Select(u => u.name)
                .ToList();

            return Json(names);
        }


        // POST: useraccounts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,name,pass,role")] useraccounts useraccounts)
        {
            if (ModelState.IsValid)
            {
                _context.Add(useraccounts);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(useraccounts);
        }

        // GET: useraccounts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var useraccounts = await _context.useraccounts.FindAsync(id);
            if (useraccounts == null)
            {
                return NotFound();
            }
            return View(useraccounts);
        }

        // POST: useraccounts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,name,pass,role")] useraccounts useraccounts)
        {
            if (id != useraccounts.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(useraccounts);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!useraccountsExists(useraccounts.Id))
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
            return View(useraccounts);
        }

        // GET: useraccounts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var useraccounts = await _context.useraccounts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (useraccounts == null)
            {
                return NotFound();
            }

            return View(useraccounts);
        }

        // POST: useraccounts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var useraccounts = await _context.useraccounts.FindAsync(id);
            if (useraccounts != null)
            {
                _context.useraccounts.Remove(useraccounts);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool useraccountsExists(int id)
        {
            return _context.useraccounts.Any(e => e.Id == id);
        }


        // logout

        public IActionResult logout()
        {

            HttpContext.Response.Cookies.Delete("Name");
            HttpContext.Response.Cookies.Delete("Role");

            HttpContext.Session.Clear();

            return RedirectToAction("login", "useraccounts");

        }

        [HttpGet]
        public IActionResult registration()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> registration(
     string name, string email, string job, string married, string gender, string location,
     string pass, string confirmPass)
        {
            // Password confirmation
            if (pass != confirmPass)
            {
                ViewData["message"] = "Passwords do not match!";
                return View();
            }

            // Check if username already exists
            bool exists = await _context.useraccounts.AnyAsync(u => u.name == name);
            if (exists)
            {
                ViewData["message"] = "Username already exists!";
                return View();
            }

            // Convert "Yes"/"No" to BIT (true/false)
            bool marriedBit = married == "Yes";

            // Insert into useraccounts table
            string role = "customer";
            string insertUserSql = "INSERT INTO useraccounts (name, pass, role) VALUES (@name, @pass, @role)";
            await _context.Database.ExecuteSqlRawAsync(insertUserSql,
                new SqlParameter("@name", name),
                new SqlParameter("@pass", pass),
                new SqlParameter("@role", role));

            // Insert into customer table
            string insertCustomerSql = @"
        INSERT INTO customer (name, email, job, married, gender, location) 
        VALUES (@name, @email, @job, @married, @gender, @location)";

            await _context.Database.ExecuteSqlRawAsync(insertCustomerSql,
                new SqlParameter("@name", name),
                new SqlParameter("@email", email),
                new SqlParameter("@job", job),
                new SqlParameter("@married", marriedBit), // ✅ FIX
                new SqlParameter("@gender", gender),
                new SqlParameter("@location", location));

            return RedirectToAction("login", "useraccounts");
        }



    }
}
