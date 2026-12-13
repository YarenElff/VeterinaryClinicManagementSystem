using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class PetFormViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Hayvan adı zorunludur.")]
        [Display(Name = "Hayvan Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hayvan türü zorunludur.")]
        [Display(Name = "Tür")]
        public string Species { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hayvan ırkı zorunludur.")]
        [Display(Name = "Irk")]
        public string Breed { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateOnly? BirthDate { get; set; }

        [Required(ErrorMessage = "Ağırlık zorunludur.")]
        [Range(typeof(decimal), "0.0001", "79228162514264337593543950335",
            ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true,
            ErrorMessage = "Ağırlık pozitif olmalıdır.")]
        [Display(Name = "Ağırlık (kg)")]
        public decimal? Weight { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (BirthDate > DateOnly.FromDateTime(DateTime.Today))
            {
                yield return new ValidationResult(
                    "Doğum tarihi gelecekte olamaz.",
                    [nameof(BirthDate)]);
            }
        }
    }
}
