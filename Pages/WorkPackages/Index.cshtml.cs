using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using si_project.Data;
using si_project.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace si_project.Pages.WorkPackages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public IndexModel(ApplicationDbContext context) => _context = context;

        public IList<WorkPackage> WorkPackages { get; set; } = new List<WorkPackage>();

        public async Task OnGetAsync()
        {
            WorkPackages = await _context.WorkPackages
                .Include(wp => wp.Project)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
