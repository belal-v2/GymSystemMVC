using GymSystem.Models.Enums;

namespace GymSystem.Models
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Speciality Speciality { get; set; }
        public ICollection<Session> TrainerSessions { get; set; } = new HashSet<Session>();
    }
}
