using GymManagementSystemGroup03.Entities.Enums;

namespace GymManagementSystemGroup03.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
