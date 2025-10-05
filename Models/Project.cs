namespace si_project.Models
{
    public class Project
    {
        public int ProjectId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int PlannedDays { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Navigation property for WorkPackages
        public ICollection<WorkPackage> WorkPackages { get; set; } = new List<WorkPackage>();

        // Navigation property for TeamMembers
        public ICollection<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();
    }
}