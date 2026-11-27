using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.Models
{
    public class Vaccination
    {
        public int Id { get; set; }

        public int PetId { get; set; }

        public Pet Pet { get; set; } = null!;

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        public string VaccineName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Aşı tarihi zorunludur.")]
        public DateOnly VaccinationDate { get; set; }

        [Required(ErrorMessage = "Sonraki doz tarihi zorunludur.")]
        public DateOnly NextDoseDate { get; set; }
    }
}