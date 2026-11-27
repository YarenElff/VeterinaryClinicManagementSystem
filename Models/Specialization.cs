using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicManagementSystem.Models
{
    public class Specialization
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        public string Name { get; set; } = string.Empty;
    }
}