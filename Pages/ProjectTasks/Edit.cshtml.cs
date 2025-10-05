using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using si_project.Data;
using si_project.Models;
using System.Linq;
using System.Threading.Tasks;

namespace si_project.Pages.ProjectTasks
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EditModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public ProjectTask ProjectTask { get; set; } = default!;

        public SelectList WorkPackageList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            ProjectTask = await _context.ProjectTasks.FindAsync(id);
            if (ProjectTask == null) return NotFound();

            WorkPackageList = new SelectList(_context.WorkPackages.AsNoTracking().ToList(), "WorkPackageId", "Name", ProjectTask.WorkPackageId);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            _context.Attach(ProjectTask).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
