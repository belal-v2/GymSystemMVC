namespace GymSystem.Models
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }
        public DateTime JoinDate { get; set; }
        public ICollection<MemberShip> MembersSubscriptions { get; set; } = new HashSet<MemberShip>();    

    }
}