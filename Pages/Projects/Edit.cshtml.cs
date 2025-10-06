using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using si_project.Data;
using si_project.Models;
using System;
using System.Threading.Tasks;

namespace si_project.Pages.Projects
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EditModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public Project Project { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Project = await _context.Projects.FindAsync(id);
            if (Project == null) return NotFound();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            // Recalculate EndDate automatically
            if (Project.StartDate != null)
            {
                Project.EndDate = Project.StartDate.AddDays(Project.PlannedDays);
            }

            _context.Attach(Project).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Projects.AnyAsync(e => e.ProjectId == Project.ProjectId))
                    return NotFound();
                throw;
            }

            return RedirectToPage("Index");
        }
    }
}
