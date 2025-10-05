using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using si_project.Data;
using si_project.Models;

namespace si_project.Pages.Assignments
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexModel(ApplicationDbContext context) => _context = context;

        public IList<Assignment> Assignments { get; set; } = default!;
        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Assignments
                .Include(a => a.Employee)
                .Include(a => a.Project)
                .Include(a => a.WorkPackage)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchString))
            {
                string searchTerm = SearchString.Trim().ToLower();
                query = query.Where(a =>
                    (a.Project.Name != null && a.Project.Name.ToLower().Contains(searchTerm))
                );
            }

            Assignments = await query.ToListAsync();
        }

        public async Task<FileResult> OnGetExportCsv()
        {
            // Same as before — but note: this exports ALL data, not filtered.
            // If you want to export only filtered results, you'd need to reuse the same logic.
            var assignments = await _context.Assignments
                .Include(a => a.Employee)
                .Include(a => a.Project)
                .Include(a => a.WorkPackage)
                .ToListAsync();

            var csvBuilder = new System.Text.StringBuilder();
            csvBuilder.AppendLine("Employee,Project,Work Package,Month,Hours,Status");

            foreach (var a in assignments)
            {
                var employeeName = $"{a.Employee?.FirstName} {a.Employee?.LastName}".Trim();
                var projectName = a.Project?.Name ?? "";
                var wpName = a.WorkPackage?.Name ?? "";
                var month = a.Month ?? "";
                var hours = a.AssignedHours.ToString();
                var status = a.Status?.ToString() ?? "";

                csvBuilder.AppendLine($"{employeeName},{projectName},{wpName},{month},{hours},{status}");
            }

            var bytes = System.Text.Encoding.UTF8.GetBytes(csvBuilder.ToString());
            var fileName = $"Assignments_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            return File(bytes, "text/csv", fileName);
        }
    }
}