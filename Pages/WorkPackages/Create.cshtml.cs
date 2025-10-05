using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using si_project.Data;
using si_project.Models;

namespace si_project.Pages.WorkPackages
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public WorkPackage WorkPackage { get; set; } = new WorkPackage();

        public SelectList ProjectList { get; set; } = default!;

        public void OnGet()
        {
            // Load projects for dropdown
            ProjectList = new SelectList(_context.Projects.AsNoTracking().ToList(), "ProjectId", "Name");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Console.WriteLine("🚀 OnPostAsync called");

            // Reload the project dropdown if page is redisplayed
            ProjectList = new SelectList(_context.Projects.AsNoTracking().ToList(), "ProjectId", "Name");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("❌ Model state invalid");

                foreach (var key in ModelState.Keys)
                {
                    var state = ModelState[key];
                    foreach (var error in state.Errors)
                    {
                        Console.WriteLine($"Validation error on {key}: {error.ErrorMessage}");
                    }
                }

                return Page();
            }

            // Attach the Project navigation property manually
            WorkPackage.Project = await _context.Projects.FindAsync(WorkPackage.ProjectId);

            _context.WorkPackages.Add(WorkPackage);
            await _context.SaveChangesAsync();

            Console.WriteLine($"💾 WorkPackage saved: {WorkPackage.Name}, ProjectId: {WorkPackage.ProjectId}");

            return RedirectToPage("Index");
        }
    }
}
