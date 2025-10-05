using System.ComponentModel.DataAnnotations;

namespace si_project.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(50)]
        public string? Position { get; set; }

        // Convenience property
        public string FullName => $"{FirstName} {LastName}";

        // Navigation property
        public ICollection<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();
    }
}
