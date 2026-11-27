using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public int PetId { get; set; }

        public Pet Pet { get; set; } = null!;

        public int VeterinarianId { get; set; }

        public Veterinarian Veterinarian { get; set; } = null!;

        public int ServiceId { get; set; }

        public Service Service { get; set; } = null!;

        [Required(ErrorMessage = "Randevu tarihi zorunludur.")]
        public DateTime AppointmentDate { get; set; }

        [Range(1, int.MaxValue)]
        public int DurationMinutes { get; set; }

        [Range(typeof(decimal), "0", "79228162514264337593543950335")]
        public decimal Price { get; set; }

        [EnumDataType(typeof(AppointmentStatus))]
        public AppointmentStatus Status { get; set; }
            = AppointmentStatus.Pending;

        public string? ExaminationNote { get; set; }
    }
}