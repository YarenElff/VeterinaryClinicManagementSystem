using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class ClinicWorkingHourCreateViewModel
    {
        [Required(ErrorMessage = "Gün seçiniz.")]
        [EnumDataType(typeof(DayOfWeek), ErrorMessage = "Geçerli bir gün seçiniz.")]
        [Display(Name = "Gün")]
        public DayOfWeek? Day { get; set; }

        [Required(ErrorMessage = "Açılış saatini giriniz.")]
        [Display(Name = "Açılış Saati")]
        public TimeOnly? OpeningTime { get; set; }

        [Required(ErrorMessage = "Kapanış saatini giriniz.")]
        [Display(Name = "Kapanış Saati")]
        public TimeOnly? ClosingTime { get; set; }
    }
}
