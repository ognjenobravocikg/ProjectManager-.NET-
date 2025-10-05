using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using si_project.Data;
using si_project.Models;
using System.Threading.Tasks;

namespace si_project.Pages.WorkPackages
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DeleteModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public WorkPackage WorkPackage { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            WorkPackage = await _context.WorkPackages.FindAsync(id);
            if (WorkPackage == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var wp = await _context.WorkPackages.FindAsync(id);
            if (wp != null)
            {
                _context.WorkPackages.Remove(wp);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("Index");
        }
    }
}
