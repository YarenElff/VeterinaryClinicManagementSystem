using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class SpecializationCreateViewModel
    {
        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [Display(Name = "Uzmanlık Alanı")]
        public string Name { get; set; } = string.Empty;
    }
}