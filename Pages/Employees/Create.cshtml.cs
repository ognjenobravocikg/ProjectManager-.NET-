using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using si_project.Data;
using si_project.Models;
using System.Threading.Tasks;

namespace si_project.Pages.Employees
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        public CreateModel(ApplicationDbContext context) => _context = context;

        [BindProperty]
        public Employee Employee { get; set; } = new Employee();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            _context.Employees.Add(Employee);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
