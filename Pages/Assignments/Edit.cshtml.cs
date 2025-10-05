using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using si_project.Data;
using si_project.Models;

namespace si_project.Pages.Assignments
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public EditModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public Assignment Assignment { get; set; } = default!;

        public SelectList EmployeeList { get; set; } = default!;
        public SelectList ProjectList { get; set; } = default!;
        public SelectList WorkPackageList { get; set; } = default!;

        // GET: Load the assignment for editing
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Assignment = await _context.Assignments
                .Include(a => a.Employee)
                .Include(a => a.Project)
                .Include(a => a.WorkPackage)
                .FirstOrDefaultAsync(a => a.AssignmentId == id);

            if (Assignment == null) return NotFound();

            LoadDropdowns();
            return Page();
        }

        // POST: Save changes
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return Page();
            }

            // Load existing assignment from DB using AssignmentId from BindProperty
            var assignmentInDb = await _context.Assignments
                .FirstOrDefaultAsync(a => a.AssignmentId == Assignment.AssignmentId);

            if (assignmentInDb == null) return NotFound();

            // Update properties
            assignmentInDb.EmployeeId = Assignment.EmployeeId;
            assignmentInDb.ProjectId = Assignment.ProjectId;
            assignmentInDb.WorkPackageId = Assignment.WorkPackageId;
            assignmentInDb.AssignedHours = Assignment.AssignedHours;
            assignmentInDb.Month = Assignment.Month;
            assignmentInDb.Status = Assignment.Status;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
        public JsonResult OnGetWorkPackages(int projectId)
        {
            var workPackages = _context.WorkPackages
                .Where(w => w.ProjectId == projectId)
                .Select(w => new { w.WorkPackageId, w.Name })
                .ToList();

            return new JsonResult(workPackages);
        }

        private void LoadDropdowns()
        {
            EmployeeList = new SelectList(_context.Employees, "EmployeeId", "FullName", Assignment?.EmployeeId);
            ProjectList = new SelectList(_context.Projects, "ProjectId", "Name", Assignment?.ProjectId);
            WorkPackageList = new SelectList(_context.WorkPackages, "WorkPackageId", "Name", Assignment?.WorkPackageId);
        }
    }
}
