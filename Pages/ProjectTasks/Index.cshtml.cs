using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using si_project.Data;
using si_project.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace si_project.Pages.ProjectTasks
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexModel(ApplicationDbContext context) => _context = context;

        public IList<ProjectTask> ProjectTasks { get; set; } = new List<ProjectTask>();

        public async Task OnGetAsync()
        {
            ProjectTasks = await _context.ProjectTasks
                .Include(t => t.WorkPackage)
                .ThenInclude(wp => wp.Project)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
