using Microsoft.AspNetCore.Mvc;
using Zain.Data;

public class viewAllPhysicalShopController : Controller
{
    private readonly ApplicationDbContext _context;

    public viewAllPhysicalShopController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult ViewPhysicalStoreVouchers()
    {
        var vouchers = _context.PhysicalStoreVouchers.ToList();
        return View(vouchers);
    }
}
