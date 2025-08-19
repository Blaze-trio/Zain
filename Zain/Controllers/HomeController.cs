using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Zain.Data;
using Zain.Models;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace Zain.Controllers
{
    public class HomeController : Controller
    {
        SqlCommand com = new SqlCommand();
        SqlDataReader dr;
        SqlConnection con = new SqlConnection();
        List<customer_account> addresses = new List<customer_account>(); 
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ApplicationDbContext context, ILogger<HomeController> logger)
        {
            _context = context; // This fixes the _context being null
            _logger = logger;
            con.ConnectionString = Zain.Properties.Resources.ConnectionString;
        }

        public IActionResult Index()
        {
           
            return View(addresses);
        }
        private void FetchData()
        {
            if (addresses.Count > 0)
            {
                addresses.Clear();
            }
            try
            {
                con.Open();
                com.Connection = con;
                com.CommandText = "select * from customer_account";

                dr = com.ExecuteReader();
                while (dr.Read())
                {
                    addresses.Add(new customer_account()
                    {
                        mobileNo = dr["MobileNo"].ToString()
                    });
                }
                con.Close();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private const string AdminUsername = "trio";
        private const string AdminPassword = "ilovetrio";
        [HttpGet]

        public IActionResult AdminLogin()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AdminLogin(string username, string password)
        {
            if (username == AdminUsername && password == AdminPassword)
            {
                return RedirectToAction("AdminDashboard");
            }
            ViewBag.ErrorMessage = "Invalid username or password.";
            return View();
        }
        public IActionResult AdminDashboard()
        {
            return View();
        }

        // GET: /Test/Dashboard
        public IActionResult Dashboard()
        {
            // Explicitly reference the dashboard view in the "Home" folder
            return View();
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View(); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = await _context.customer_account
    .FirstOrDefaultAsync(u => u.mobileNo.Trim() == username.Trim() && u.pass.Trim() == password.Trim());

            if (user != null)
            {
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return View(); // Again, no need to specify "Home/Login"
            }
        }
        public async Task<IActionResult> ViewCustomerAccounts()
        {
            // Retrieve all customer accounts from the database
            var customerAccounts = await _context.customer_account.ToListAsync();

            // Pass the list of customer accounts to the view
            return View(customerAccounts);
        }

    }
}
