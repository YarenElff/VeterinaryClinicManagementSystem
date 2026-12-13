using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class VaccinationFormViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [Display(Name = "Aşı Adı")]
        public string VaccineName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Uygulama tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Uygulama Tarihi")]
        public DateOnly? VaccinationDate { get; set; }

        [Required(ErrorMessage = "Sonraki doz tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Sonraki Doz Tarihi")]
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
