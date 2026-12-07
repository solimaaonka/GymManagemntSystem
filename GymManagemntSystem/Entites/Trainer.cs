using GymManagemntSystem.Entites.Enums;

namespace GymManagemntSystem.Entites
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }

        public Specilatiess specilatiess { get; set; }

        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
