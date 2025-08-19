using Microsoft.AspNetCore.Mvc;
using Zain.Data;
using Zain.Models;
using Microsoft.EntityFrameworkCore;

namespace Zain.Controllers
{
    public class TestController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TestController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Test/Login

        // GET: /Test/Dashboard
        public IActionResult Dashboard()
        {
            // Explicitly reference the dashboard view in the "Home" folder
            return View("Home/Dashboard");
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View("Login"); // No need to specify "Home/Login", just use "Login"
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = await _context.customer_account
                .FirstOrDefaultAsync(u => u.mobileNo == username && u.pass == password);

            if (user != null)
            {
                return RedirectToAction("Dashboard");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View("Login"); // Again, no need to specify "Home/Login"
            }
        }
    }
}
