using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.DTOs
{
    public class VaccinationWriteDto : IValidatableObject
    {
        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        public string VaccineName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uygulama tarihi zorunludur.")]
        public DateOnly? VaccinationDate { get; set; }

        [Required(ErrorMessage = "Sonraki doz tarihi zorunludur.")]
        public DateOnly? NextDoseDate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (VaccinationDate.HasValue && NextDoseDate.HasValue &&
                NextDoseDate.Value < VaccinationDate.Value)
            {
                yield return new ValidationResult(
                    "Sonraki doz tarihi uygulama tarihinden önce olamaz.",
                    [nameof(NextDoseDate)]);
            }
        }
    }
}
