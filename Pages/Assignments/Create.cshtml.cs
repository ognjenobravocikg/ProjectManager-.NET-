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
            Console.WriteLine("OnGet called - loading dropdowns");
            LoadDropdowns();
            return Page();
        }

        public JsonResult OnGetWorkPackages(int projectId)
        {
            var workPackages = _context.WorkPackages
                .Where(w => w.ProjectId == projectId)
                .Select(w => new { id = w.WorkPackageId, text = w.Name }) // Use explicit names for JS
                .ToList();

            return new JsonResult(workPackages);
        }


        public async Task<IActionResult> OnPostAsync()
        {
            Console.WriteLine("OnPostAsync called");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("ModelState is invalid:");
                foreach (var key in ModelState.Keys)
                {
                    var errors = ModelState[key].Errors;
                    if (errors.Count > 0)
                        Console.WriteLine($"{key}: {string.Join(", ", errors.Select(e => e.ErrorMessage))}");
                }

                // Reload dropdowns with the currently selected project
                LoadDropdowns(Assignment.ProjectId);
                return Page();
            }

            Console.WriteLine($"Adding Assignment: EmployeeId={Assignment.EmployeeId}, ProjectId={Assignment.ProjectId}, WorkPackageId={Assignment.WorkPackageId}, Hours={Assignment.AssignedHours}, Month={Assignment.Month}, Status={Assignment.Status}");

            _context.Assignments.Add(Assignment);
            await _context.SaveChangesAsync();

            Console.WriteLine("Assignment saved successfully, redirecting to Index");
            return RedirectToPage("Index");
        }

        private void LoadDropdowns(int? selectedProjectId = null)
        {
            var employees = _context.Employees.ToList();
            var projects = _context.Projects.ToList();

            var projectId = selectedProjectId ?? projects.FirstOrDefault()?.ProjectId;

            var workPackages = _context.WorkPackages
                .Where(w => w.ProjectId == projectId)
                .Select(w => new { w.WorkPackageId, w.Name })  // Ensure Name is selected
                .ToList();

            EmployeeList = new SelectList(employees, "EmployeeId", "FullName", employees.FirstOrDefault()?.EmployeeId);
            ProjectList = new SelectList(projects, "ProjectId", "Name", projectId);
            WorkPackageList = new SelectList(workPackages, "WorkPackageId", "Name", workPackages.FirstOrDefault()?.WorkPackageId);

            Console.WriteLine($"Dropdowns loaded: Employees={employees.Count}, Projects={projects.Count}, WorkPackages={workPackages.Count}");
        }

    }
}
