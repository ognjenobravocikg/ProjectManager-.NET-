using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace si_project.Models
{
    public class ProjectTask
    {
        public int ProjectTaskId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int PlannedHours { get; set; }

        // FK -> WorkPackage
        [Required]
        public int WorkPackageId { get; set; }

        [BindNever] // prevent model binding from the form
        public WorkPackage? WorkPackage { get; set; } 
    }
}
