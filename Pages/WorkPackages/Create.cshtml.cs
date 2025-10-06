using System.Collections.Generic;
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

        // Dropdown with just the project id and name for binding
        public SelectList ProjectList { get; set; } = default!;

        // List with planned days for JS
        public List<Project> ProjectData { get; set; } = new List<Project>();

        public void OnGet()
        {
            LoadProjects();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            LoadProjects();

            if (!ModelState.IsValid)
                return Page();

            WorkPackage.Project = await _context.Projects.FindAsync(WorkPackage.ProjectId);

            _context.WorkPackages.Add(WorkPackage);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }

        private void LoadProjects()
        {
            ProjectData = _context.Projects.AsNoTracking().ToList();
            ProjectList = new SelectList(ProjectData, "ProjectId", "Name");
        }
    }
}
