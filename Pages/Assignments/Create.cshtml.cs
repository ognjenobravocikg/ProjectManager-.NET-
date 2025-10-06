using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using si_project.Data;
using si_project.Models;

namespace si_project.Pages.Assignments
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Assignment Assignment { get; set; } = new Assignment();

        public SelectList EmployeeList { get; set; } = default!;
        public SelectList ProjectList { get; set; } = default!;
        public SelectList WorkPackageList { get; set; } = default!;

        public IActionResult OnGet()
        {
            LoadDropdowns();
            return Page();
        }

        // ✅ Called via AJAX from JS when project is selected
        public JsonResult OnGetWorkPackages(int projectId)
        {
            var workPackages = _context.WorkPackages
                .Where(w => w.ProjectId == projectId)
                .Select(w => new
                {
                    id = w.WorkPackageId,
                    text = w.Name,
                    plannedDays = w.PlannedDays
                })
                .ToList();

            return new JsonResult(workPackages);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Reload dropdowns if validation fails
                LoadDropdowns(Assignment.ProjectId);
                return Page();
            }

            // ✅ Server-side validation to prevent giving fewer than planned hours
            var wp = await _context.WorkPackages.FindAsync(Assignment.WorkPackageId);
            if (wp != null)
            {
                var minHours = wp.PlannedDays * 8;
                if (Assignment.AssignedHours < minHours)
                {
                    ModelState.AddModelError("Assignment.AssignedHours",
                        $"Assigned hours ({Assignment.AssignedHours}) cannot be less than Work Package requirement ({minHours} hours).");

                    LoadDropdowns(Assignment.ProjectId);
                    return Page();
                }
            }

            _context.Assignments.Add(Assignment);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }

        private void LoadDropdowns(int? selectedProjectId = null)
        {
            var employees = _context.Employees.ToList();
            var projects = _context.Projects.ToList();
            var projectId = selectedProjectId ?? projects.FirstOrDefault()?.ProjectId;

            var workPackages = _context.WorkPackages
                .Where(w => w.ProjectId == projectId)
                .Select(w => new { w.WorkPackageId, w.Name })
                .ToList();

            EmployeeList = new SelectList(employees, "EmployeeId", "FullName");
            ProjectList = new SelectList(projects, "ProjectId", "Name", projectId);
            WorkPackageList = new SelectList(workPackages, "WorkPackageId", "Name");
        }
    }
}
