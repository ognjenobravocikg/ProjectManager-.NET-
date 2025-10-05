using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace si_project.Models
{
    public class Assignment
    {
        public int AssignmentId { get; set; }

        // Employee FK
        [Required]
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; } = default!;

        // Project FK
        [Required]
        public int ProjectId { get; set; }
        public Project? Project { get; set; } = default!;

        // WorkPackage FK
        [Required]
        public int WorkPackageId { get; set; }
        public WorkPackage? WorkPackage { get; set; } = default!;

        // Assignment details
        [Required]
        [Range(0, int.MaxValue)]
        public int AssignedHours { get; set; }

        [Required]
        [StringLength(7)]
        [RegularExpression(@"^\d{4}-\d{2}$", ErrorMessage = "Month must be in format YYYY-MM")]
        public string Month { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Planned";

        [NotMapped]
        public string EmployeeFullName => Employee is not null
            ? $"{Employee.FirstName} {Employee.LastName}"
            : "(No Employee)";
    }
}
