using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Sockets;
using Zain.Data;
using Zain.Models;

public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }


    public async Task<IActionResult> Index()
    {
        // Query the database directly using the DbContext
        var customerAccounts = _context.AllCustomerAccounts.ToList();  // Assuming AllCustomerAccounts is a view in your DB

        var vouchers = _context.PhysicalStoreVouchers.ToList();
        var ticket = _context.AllResolvedTickets.ToList();
        var customerwallet = _context.CustomerWallets.ToList();
        var AccountPlanResultsTask = await _context.GetAccountPlanResultsAsync();


        var viewModel = new AdminDashboard
        {
            CustomerAccounts = customerAccounts,
            Vouchers = vouchers,
            Tickets = ticket,
            ViewCustomerWallets = customerwallet,
            AccountUsageResults = null,
            AccountSMSOffersResults = null,
            AccountPlanResults = AccountPlanResultsTask
        };

        return View(viewModel);
    }
    [HttpPost]
    [Route("Admin/UsageSearch")]

    // In your controller action:
    public async Task<IActionResult> Index(string mobileNo, DateTime? startDate)
    {
        var customerAccounts = _context.AllCustomerAccounts.ToList();
        var vouchers = _context.PhysicalStoreVouchers.ToList();
        var tickets = _context.AllResolvedTickets.ToList();
        var customerwallet = _context.CustomerWallets.ToList();
        var AccountPlanResultsTask = await _context.GetAccountPlanResultsAsync();
        // Default the startDate to a reasonable date if it's null or invalid
        startDate = startDate ?? DateTime.Now;

        var accountUsageResults = await _context.GetAccountUsagePlanAsync(mobileNo, startDate.Value);

        var viewModel = new AdminDashboard
        {
            CustomerAccounts = customerAccounts,
            Vouchers = vouchers,
            Tickets = tickets,
            ViewCustomerWallets = customerwallet,
            AccountUsageResults = accountUsageResults,
            AccountSMSOffersResults = null,
            AccountPlanResults = AccountPlanResultsTask
        };

        return View(viewModel);
    }
    [HttpPost]
    [Route("Admin/PlanDateSearch")]
    public async Task<IActionResult> Index(string? mobileNo, DateTime? startDate, DateTime? sub_date, int? plan_id)
    {
        // Fetching all necessary dashboard data
        var customerAccounts = _context.AllCustomerAccounts.ToList();
        var vouchers = _context.PhysicalStoreVouchers.ToList();
        var tickets = _context.AllResolvedTickets.ToList();
        var customerwallet = _context.CustomerWallets.ToList();
        // Initialize result lists
        List<AccountUsagePlanResult> accountUsageResults = null;
        List<AccountPlandateResult> accountPlandateResults = null;

        // Handle Account_Usage_Plan search
        if (!string.IsNullOrEmpty(mobileNo) && startDate.HasValue)
        {
            accountUsageResults = await _context.GetAccountUsagePlanAsync(mobileNo, startDate.Value);
        }

        // Handle Account_Plan_date search
        if (sub_date.HasValue && plan_id.HasValue)
        {
            accountPlandateResults = await _context.GetAccountPlandateResultAsync(sub_date.Value, plan_id.Value);
        }

        // Create and pass the view model
        var viewModel = new AdminDashboard
        {
            CustomerAccounts = customerAccounts,
            Vouchers = vouchers,
            Tickets = tickets,
            ViewCustomerWallets = customerwallet,
            AccountUsageResults = accountUsageResults,
            AccountPlandateResults = accountPlandateResults
        };

        return View(viewModel);
    }
    [HttpPost]
    [Route("Admin/SMSOffersSearch")]
    public async Task<IActionResult> Index(string mobileNum)
    {
        // Validate input
        if (string.IsNullOrEmpty(mobileNum))
        {
            ViewBag.Message = "Please enter a valid mobile number.";
            return RedirectToAction("Index");
        }

        // Fetch the results of Account_SMS_Offers
        var smsOffersResults = await _context.GetAccountSMSOffersAsync(mobileNum);

        // Fetch the other dashboard data
        var customerAccounts = _context.AllCustomerAccounts.ToList();
        var vouchers = _context.PhysicalStoreVouchers.ToList();
        var tickets = _context.AllResolvedTickets.ToList();
        var customerwallet = _context.CustomerWallets.ToList();

        // Prepare the view model
        var viewModel = new AdminDashboard
        {
            CustomerAccounts = customerAccounts,
            Vouchers = vouchers,
            Tickets = tickets,
            ViewCustomerWallets = customerwallet,
            AccountUsageResults = null,
            AccountPlandateResults = null,
            AccountSMSOffersResults = smsOffersResults
        };

        return View(viewModel);
    }

    [HttpPost]
    [Route("Admin/BenefitsAccount")]
    public async Task<IActionResult> Index(string mobileNum, int planId)
    {
        if (!string.IsNullOrEmpty(mobileNum) && planId > 0)
        {
            // Call the stored procedure
            await _context.ExecuteBenefitsAccountProcedureAsync(mobileNum, planId);
            ViewBag.Message = "Stored procedure executed successfully!";
        }
        else
        {
            ViewBag.Message = "Invalid input. Please check the mobile number or plan ID.";
        }

        // Fetch the necessary data for the admin dashboard
        var customerAccounts = await _context.AllCustomerAccounts.ToListAsync();
        var vouchers = await _context.PhysicalStoreVouchers.ToListAsync();
        var tickets = await _context.AllResolvedTickets.ToListAsync();
        var customerwallet = _context.CustomerWallets.ToList();
        var AccountPlanResultsTask = await _context.GetAccountPlanResultsAsync();

        var viewModel = new AdminDashboard
        {
            CustomerAccounts = customerAccounts,
            Vouchers = vouchers,
            Tickets = tickets,
            ViewCustomerWallets = customerwallet,
            AccountUsageResults = null,
            AccountPlandateResults = null,
            AccountSMSOffersResults = null,
            AccountPlanResults = AccountPlanResultsTask
        };

        return View(viewModel);
    }
    
}