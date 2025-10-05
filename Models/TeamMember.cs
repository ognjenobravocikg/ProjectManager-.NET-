namespace si_project.Models
{
    public class TeamMember
    {
        // Composite key: TeamId + EmployeeId
        public int TeamId { get; set; }
        public int EmployeeId { get; set; }

        // Navigation properties
        public Team Team { get; set; } = default!;
        public Employee Employee { get; set; } = default!;
    }
}
