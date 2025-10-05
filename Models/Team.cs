namespace si_project.Models
{
    public class Team
    {
        public int TeamId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        // Navigation property for TeamMembers (fixes CS1061)
        public ICollection<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();
    }
}
