using GymManagemntSystem.Entites.Enums;
using System.Data;

namespace GymManagemntSystem.Entites
{
    public abstract class GymUser : BaseEntity
    {
        public string Name { get; set; } = default!;

        public string Email { get; set; } = default!;

        public string Phone { get; set; } = default!;

        public DateTime DateOfBirth { get; set; }

        public Address Address { get; set; } = default!;
        public Gender Gender { get; set; }


    }
}
