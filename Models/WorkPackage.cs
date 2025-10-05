using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace si_project.Models
{
    public class WorkPackage
    {
        public int WorkPackageId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int PlannedDays { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Foreign key to Project
        [Required]
        public int ProjectId { get; set; }

        [BindNever] // don't try to bind the navigation property from form
        public Project? Project { get; set; }

        // Navigation to tasks
        public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    }
}
