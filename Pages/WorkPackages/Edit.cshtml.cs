using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using si_project.Data;
using si_project.Models;
using System.Linq;
using System.Threading.Tasks;

namespace si_project.Pages.WorkPackages
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EditModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public WorkPackage WorkPackage { get; set; } = default!;

        public SelectList ProjectList { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            WorkPackage = await _context.WorkPackages.FindAsync(id);
            if (WorkPackage == null) return NotFound();

            ProjectList = new SelectList(_context.Projects.AsNoTracking().ToList(), "ProjectId", "Name", WorkPackage.ProjectId);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            _context.Attach(WorkPackage).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
