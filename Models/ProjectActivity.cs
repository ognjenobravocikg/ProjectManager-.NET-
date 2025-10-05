namespace si_project.Models
{
    public class ProjectActivity
    {
        public int ProjectActivityId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int PlannedHours { get; set; }

        // Foreign Key
        public int ProjectTaskId { get; set; }
        public ProjectTask ProjectTask { get; set; } = null!;

        // Navigation
        public ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();
    }
}
