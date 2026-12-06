using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class SpecializationEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [Display(Name = "Uzmanlık Alanı")]
        public string Name { get; set; } = string.Empty;
    }
}