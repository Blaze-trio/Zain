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
    public class customer_profileController : Controller
    {
        private readonly ApplicationDbContext _context;

        public customer_profileController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: customer_profile
        public async Task<IActionResult> Index()
        {
            return View(await _context.customer_profile.ToListAsync());
        }

        // GET: customer_profile/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer_profile = await _context.customer_profile
                .FirstOrDefaultAsync(m => m.nationalID == id);
            if (customer_profile == null)
            {
                return NotFound();
            }

            return View(customer_profile);
        }

        // GET: customer_profile/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: customer_profile/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NationalID,FirstName,LastName,Email,Address,DateOfBirth")] customer_profile customer_profile)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customer_profile);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(customer_profile);
        }

        // GET: customer_profile/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer_profile = await _context.customer_profile.FindAsync(id);
            if (customer_profile == null)
            {
                return NotFound();
            }
            return View(customer_profile);
        }

        // POST: customer_profile/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("NationalID,FirstName,LastName,Email,Address,DateOfBirth")] customer_profile customer_profile)
        {
            if (id != customer_profile.nationalID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customer_profile);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!customer_profileExists(customer_profile.nationalID))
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
            return View(customer_profile);
        }

        // GET: customer_profile/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer_profile = await _context.customer_profile
                .FirstOrDefaultAsync(m => m.nationalID == id);
            if (customer_profile == null)
            {
                return NotFound();
            }

            return View(customer_profile);
        }

        // POST: customer_profile/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer_profile = await _context.customer_profile.FindAsync(id);
            if (customer_profile != null)
            {
                _context.customer_profile.Remove(customer_profile);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool customer_profileExists(int id)
        {
            return _context.customer_profile.Any(e => e.nationalID == id);
        }
    }
}
