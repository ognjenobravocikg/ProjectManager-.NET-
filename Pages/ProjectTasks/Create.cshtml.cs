using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using si_project.Data;
using si_project.Models;

namespace si_project.Pages.ProjectTasks
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public ProjectTask ProjectTask { get; set; } = new ProjectTask();

        public SelectList WorkPackageList { get; set; } = default!;

        public async Task OnGetAsync()
        {
            // include Project name in display for clarity
            var workPackages = await _context.WorkPackages
                .Include(w => w.Project)
                .Select(w => new
            {
              w.WorkPackageId,
              DisplayName = w.Name + " (" + w.Project.Name + ")",
              w.PlannedDays
            })
            .ToListAsync();

            WorkPackageList = new SelectList(workPackages, "WorkPackageId", "DisplayName");

        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // re-populate WorkPackageList if model state invalid
                await OnGetAsync();
                return Page();
            }

            _context.ProjectTasks.Add(ProjectTask);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
