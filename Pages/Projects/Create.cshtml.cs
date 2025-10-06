using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using si_project.Data;
using si_project.Models;
using System;
using System.Threading.Tasks;

namespace si_project.Pages.Projects
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public Project Project { get; set; } = new Project();

        public void OnGet()
        {
            // Set default StartDate to today
            Project.StartDate = DateTime.Today;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // Calculate EndDate based on StartDate + PlannedDays
            Project.EndDate = Project.StartDate.AddDays(Project.PlannedDays);

            _context.Projects.Add(Project);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
