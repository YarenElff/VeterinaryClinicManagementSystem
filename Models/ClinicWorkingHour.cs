using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.Models
{
    public class ClinicWorkingHour
    {
        public int Id { get; set; }

        [EnumDataType(typeof(DayOfWeek))]
        public DayOfWeek Day { get; set; }

        public TimeOnly OpeningTime { get; set; }

        public TimeOnly ClosingTime { get; set; }
    }
}