using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using si_project.Data;
using si_project.Models;

namespace si_project.Pages.Employees
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Employee Employee { get; set; } = default!;
        public List<Assignment> Assignments { get; set; } = new();
        public List<Assignment> PlannedAssignments { get; set; } = new();
        public List<Assignment> InProgressAssignments { get; set; } = new();
        public List<Assignment> DoneAssignments { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (Employee == null)
                return NotFound();

            Assignments = await _context.Assignments
                .Include(a => a.Project)
                .Include(a => a.WorkPackage)
                .Where(a => a.EmployeeId == id)
                .ToListAsync();

            PlannedAssignments = Assignments.Where(a => a.Status == "Planned").ToList();
            InProgressAssignments = Assignments.Where(a => a.Status == "InProgress").ToList();
            DoneAssignments = Assignments.Where(a => a.Status == "Done").ToList();

            return Page();
        }
    }
}
