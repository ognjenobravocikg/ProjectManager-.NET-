using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using si_project.Data;
using si_project.Models;

namespace si_project.Pages.Assignments
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DetailsModel(ApplicationDbContext context) => _context = context;

        public Assignment Assignment { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Assignment = await _context.Assignments
                .Include(a => a.Employee)
                .Include(a => a.Project)
                .Include(a => a.WorkPackage)
                .FirstOrDefaultAsync(a => a.AssignmentId == id);

            if (Assignment == null) return NotFound();
            return Page();
        }
    }
}
