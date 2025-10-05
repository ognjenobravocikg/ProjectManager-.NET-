using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using si_project.Data;
using si_project.Models;
using System.Threading.Tasks;

namespace si_project.Pages.Projects
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Project Project { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Project = await _context.Projects
                .Include(p => p.WorkPackages)
                .ThenInclude(wp => wp.Tasks)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProjectId == id);

            if (Project == null)
                return NotFound();

            return Page();
        }
    }
}
