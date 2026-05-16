using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMS_MT5.Data;
using SMS_MT5.Models;
using System;
using System.Linq;

namespace SMS_MT5.Controllers
{
    public class MessageController : Controller
    {
        private readonly ApplicationDbContext db; 
        public MessageController(ApplicationDbContext _db)
        {
            this.db = _db;
        }

        // Show all contacts + messages (Dashboard)
        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null) 
                return RedirectToAction("Login", "Identity");

            int userId = HttpContext.Session.GetInt32("UserId") ?? 0; 
            var contacts = db.Contacts
                .Where(c => c.UserId == userId)
                .ToList();

            return View(contacts);
        }

        // GET: Add Contact
        public IActionResult AddContact()
        {
            return View();
        }

        // POST: Add Contact
        [HttpPost]
        public IActionResult AddContact(Contact contact)
        {
            if (!ModelState.IsValid)
            {
                return View(contact);
            }

            // ✅ Logged-in user find karo
            var username = HttpContext.Session.GetString("Username"); 
            var user = db.Users.FirstOrDefault(u => u.UserName == username);

            if (user == null)
            {
                ModelState.AddModelError("", "User not logged in.");
                return View(contact);
            }

            // ✅ Foreign key set karo
            contact.UserId = user.Id;

            db.Contacts.Add(contact);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        // Messages for Contact
        public IActionResult Chat(int id)
        {
            var contact = db.Contacts.FirstOrDefault(c => c.Id == id);
            if (contact == null) return NotFound();

            var messages = db.Messages
                .Where(m => m.ContactId == id)
                .OrderByDescending(m => m.SentAt)
                .ToList();

            ViewBag.Contact = contact;
            return View(messages);
        }

        [HttpPost]
        public IActionResult SendMessage(int contactId, string content)
        {
            if (string.IsNullOrEmpty(content))
                return RedirectToAction("Chat", new { id = contactId });

            var msg = new Message
            {
                ContactId = contactId,
                Content = content,
                SentAt = DateTime.Now
            };

            db.Messages.Add(msg);
            db.SaveChanges();

            return RedirectToAction("Chat", new { id = contactId });
        }
    }
}
