using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class ServiceEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Hizmet Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hizmet süresi zorunludur.")]
        [Range(1, int.MaxValue,
            ErrorMessage = "Hizmet süresi pozitif olmalıdır.")]
        [Display(Name = "Süre (Dakika)")]
        public int? DurationMinutes { get; set; }

        [Required(ErrorMessage = "Hizmet ücreti zorunludur.")]
        [Range(typeof(decimal), "0", "79228162514264337593543950335",
            ErrorMessage = "Hizmet ücreti negatif olamaz.")]
        [Display(Name = "Ücret (TL)")]
        public decimal? Price { get; set; }
    }
}