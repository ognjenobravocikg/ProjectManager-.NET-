using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using si_project.Data;
using si_project.Models;
using System.Threading.Tasks;

namespace si_project.Pages.WorkPackages
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DetailsModel(ApplicationDbContext context) => _context = context;

        public WorkPackage WorkPackage { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            WorkPackage = await _context.WorkPackages
                .Include(wp => wp.Project)
                .Include(wp => wp.Tasks)
                .AsNoTracking()
                .FirstOrDefaultAsync(wp => wp.WorkPackageId == id);

            if (WorkPackage == null) return NotFound();
            return Page();
        }
    }
}
