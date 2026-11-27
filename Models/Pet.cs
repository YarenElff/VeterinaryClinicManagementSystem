using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.Models
{
    public class Pet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hayvan adı zorunludur.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hayvan türü zorunludur.")]
        public string Species { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hayvan ırkı zorunludur.")]
        public string Breed { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        public DateOnly BirthDate { get; set; }

        [Range(typeof(decimal), "0.0001", "79228162514264337593543950335",
            ErrorMessage = "Kilo pozitif olmalıdır.")]
        public decimal Weight { get; set; }

        [Required]
        public string OwnerId { get; set; } = string.Empty;

        public ApplicationUser Owner { get; set; } = null!;
    }
}