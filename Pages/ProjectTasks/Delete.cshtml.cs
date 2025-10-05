using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using si_project.Data;
using si_project.Models;

namespace si_project.Pages.ProjectTasks
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public DeleteModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public ProjectTask ProjectTask { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            ProjectTask = await _context.ProjectTasks
                .Include(t => t.WorkPackage)
                .ThenInclude(w => w.Project)
                .FirstOrDefaultAsync(t => t.ProjectTaskId == id);

            if (ProjectTask == null) return NotFound();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ProjectTask.ProjectTaskId == 0)
                return NotFound();

            var task = await _context.ProjectTasks.FindAsync(ProjectTask.ProjectTaskId);
            if (task != null)
            {
                _context.ProjectTasks.Remove(task);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("Index");
        }

    }
}
