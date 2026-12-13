using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class VeterinarianAvailabilityCreateViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Veteriner seçiniz.")]
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir veteriner seçiniz.")]
        [Display(Name = "Veteriner")]
        public int? VeterinarianId { get; set; }

        [Required(ErrorMessage = "Gün seçiniz.")]
        [EnumDataType(typeof(DayOfWeek), ErrorMessage = "Geçerli bir gün seçiniz.")]
        [Display(Name = "Gün")]
        public DayOfWeek? Day { get; set; }

        [Required(ErrorMessage = "Başlangıç saatini giriniz.")]
        [DataType(DataType.Time)]
        [Display(Name = "Başlangıç Saati")]
        public TimeOnly? StartTime { get; set; }

        [Required(ErrorMessage = "Bitiş saatini giriniz.")]
        [DataType(DataType.Time)]
        [Display(Name = "Bitiş Saati")]
        public TimeOnly? EndTime { get; set; }

        [BindNever]
        public List<SelectListItem> Veterinarians { get; set; } = [];

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartTime.HasValue && EndTime.HasValue && StartTime.Value >= EndTime.Value)
            {
                yield return new ValidationResult(
                    "Başlangıç saati bitiş saatinden önce olmalıdır.",
                    [nameof(StartTime), nameof(EndTime)]);
            }
        }
    }
}
