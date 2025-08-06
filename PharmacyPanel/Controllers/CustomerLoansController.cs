using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyPanel.Models;
using System.Threading.Tasks;

namespace PharmacyPanel.Controllers
{
    public class CustomerLoansController : Controller
    {
        private readonly PanelContext _context;

        public CustomerLoansController(PanelContext context)
        {
            _context = context;
        }

        // GET: CustomerLoans
        public async Task<IActionResult> Index()
        {
            var loans = await _context.CustomerLoans.ToListAsync();
            return View(loans);
        }

        // GET: CustomerLoans/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CustomerLoans/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerLoan loan)
        {
            if (ModelState.IsValid)
            {
                _context.Add(loan);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(loan);
        }

        // POST: CustomerLoans/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var loan = await _context.CustomerLoans.FindAsync(id);
            if (loan != null)
            {
                _context.CustomerLoans.Remove(loan);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}