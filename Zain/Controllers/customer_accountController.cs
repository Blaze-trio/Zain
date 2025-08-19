using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Zain.Data;
using Zain.Models;

namespace Zain.Controllers
{
    public class customer_accountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public customer_accountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: customer_account
        public async Task<IActionResult> Index()
        {
            var customerAccounts = await _context.GetAllCustomerAccountsAsync(); // Use the method from DbContext
            return View(customerAccounts); // Pass the result to the view
        }


        // GET: customer_account/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer_account = await _context.customer_account
                .Include(c => c.CustomerProfile)
                .FirstOrDefaultAsync(m => m.mobileNo == id);
            if (customer_account == null)
            {
                return NotFound();
            }

            return View(customer_account);
        }

        // GET: customer_account/Create
        public IActionResult Create()
        {
            ViewData["NationalID"] = new SelectList(_context.customer_profile, "NationalID", "Address");
            return View();
        }

        // POST: customer_account/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MobileNo,Password,Balance,AccountType,StartDate,Status,Points,NationalID")] customer_account customer_account)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customer_account);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["NationalID"] = new SelectList(_context.customer_profile, "NationalID", "Address", customer_account.nationalID);
            return View(customer_account);
        }

        // GET: customer_account/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer_account = await _context.customer_account.FindAsync(id);
            if (customer_account == null)
            {
                return NotFound();
            }
            ViewData["NationalID"] = new SelectList(_context.customer_profile, "NationalID", "Address", customer_account.nationalID);
            return View(customer_account);
        }

        // POST: customer_account/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("MobileNo,Password,Balance,AccountType,StartDate,Status,Points,NationalID")] customer_account customer_account)
        {
            if (id != customer_account.mobileNo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customer_account);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!customer_accountExists(customer_account.mobileNo))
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
            ViewData["NationalID"] = new SelectList(_context.customer_profile, "NationalID", "Address", customer_account.nationalID);
            return View(customer_account);
        }

        // GET: customer_account/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer_account = await _context.customer_account
                .Include(c => c.CustomerProfile)
                .FirstOrDefaultAsync(m => m.mobileNo == id);
            if (customer_account == null)
            {
                return NotFound();
            }

            return View(customer_account);
        }

        // POST: customer_account/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var customer_account = await _context.customer_account.FindAsync(id);
            if (customer_account != null)
            {
                _context.customer_account.Remove(customer_account);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool customer_accountExists(string id)
        {
            return _context.customer_account.Any(e => e.mobileNo == id);
        }
    }
}
