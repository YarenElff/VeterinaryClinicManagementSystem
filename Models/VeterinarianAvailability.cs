using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.Models
{
    public class VeterinarianAvailability
    {
        public int Id { get; set; }

        public int VeterinarianId { get; set; }

        public Veterinarian Veterinarian { get; set; } = null!;

        [EnumDataType(typeof(DayOfWeek))]
        public DayOfWeek Day { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }
    }
}