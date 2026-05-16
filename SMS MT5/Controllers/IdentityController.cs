using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMS_MT5.Data;
using SMS_MT5.Models;
using System.Linq;

namespace SMS_MT5.Controllers
{
    public class IdentityController : Controller
    {
        private readonly ApplicationDbContext db; 
        public IdentityController(ApplicationDbContext _db)
        {
            this.db = _db;
        }

        // LOGOUT 
        public IActionResult LogOut()
        {
            HttpContext.Session.Clear();
            Response.Cookies.Delete(".AspNetCore.Session");
            return RedirectToAction("Login");
        }

        // DASHBOARD
        [HttpGet]
        public IActionResult Dashboard()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username"))) // ✅ Fixed
                return RedirectToAction("Login");

            return RedirectToAction("Index", "Message");
        }

        // LOGIN GET
        public IActionResult Login() => View();

        // LOGIN POST
        [HttpPost]
        public IActionResult Login(User log)
        {
            var logi = db.Users
                .FirstOrDefault(a => a.Password == log.Password &&
                                    (a.Email == log.Email || a.UserName == log.UserName));

            if (logi != null)
            {
                HttpContext.Session.SetString("Username", logi.UserName ?? ""); // ✅ Fixed
                HttpContext.Session.SetInt32("UserId", logi.Id);
                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "Invalid credentials!";
            return View(log);
        }

        // REGISTER GET
        public IActionResult Register() => View();

        // REGISTER POST
        [HttpPost]
        public IActionResult Register(User Reg)
        {
            if (db.Users.Any(u => u.UserName == Reg.UserName))
                ModelState.AddModelError("UserName", "Username already taken");

            if (db.Users.Any(u => u.Email == Reg.Email))
                ModelState.AddModelError("Email", "Email already registered");

            if (!ModelState.IsValid)
                return View(Reg);

            db.Users.Add(Reg);
            db.SaveChanges();
            return RedirectToAction("Login");
        }
    }
}
