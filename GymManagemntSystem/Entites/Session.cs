using System.Buffers.Text;

namespace GymManagemntSystem.Entites
{
    public class Session : BaseEntity
    {
        public string Description { get; set; }

        public int Capacity { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndTime { get; set; }

        public Trainer Trainer { get; set; } = default!;

        public int TrainerId { get; set; }

    }
}
