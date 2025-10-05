using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using si_project.Data;
using si_project.Models;
using System.Threading.Tasks;

namespace si_project.Pages.ProjectTasks
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DetailsModel(ApplicationDbContext context) => _context = context;

        public ProjectTask ProjectTask { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            ProjectTask = await _context.ProjectTasks
                .Include(t => t.WorkPackage)
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.ProjectTaskId == id);

            if (ProjectTask == null) return NotFound();
            return Page();
        }
    }
}
