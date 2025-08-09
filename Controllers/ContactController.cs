using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using PortfolioWebsite.Models;
using System.Collections.Generic;

public class ContactController : Controller
{
    private const string SessionContactsKey = "CONTACTS";

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Submit(ContactMessage model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ContactError"] = "Please fix errors and try again.";
            return RedirectToAction("Index");
        }

        var s = HttpContext.Session.GetString(SessionContactsKey);
        var list = string.IsNullOrEmpty(s)
            ? new List<ContactMessage>()
            : JsonSerializer.Deserialize<List<ContactMessage>>(s) ?? new List<ContactMessage>();

        list.Add(model);
        HttpContext.Session.SetString(SessionContactsKey, JsonSerializer.Serialize(list));

        TempData["ContactSuccess"] = "Message sent (stored in session). Thank you.";
        return RedirectToAction("Index");
    }

    public IActionResult Messages()
    {
        var s = HttpContext.Session.GetString(SessionContactsKey);
        var list = string.IsNullOrEmpty(s)
            ? new List<ContactMessage>()
            : JsonSerializer.Deserialize<List<ContactMessage>>(s) ?? new List<ContactMessage>();

        return View(list);
    }
}
