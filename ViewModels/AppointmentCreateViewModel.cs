using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class AppointmentCreateViewModel
    {
        [Required(ErrorMessage = "Evcil hayvan seçiniz.")]
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir evcil hayvan seçiniz.")]
        [Display(Name = "Evcil Hayvan")]
        public int? PetId { get; set; }

        [Required(ErrorMessage = "Hizmet seçiniz.")]
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir hizmet seçiniz.")]
        [Display(Name = "Hizmet")]
        public int? ServiceId { get; set; }

        [Required(ErrorMessage = "Veteriner seçiniz.")]
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir veteriner seçiniz.")]
        [Display(Name = "Veteriner")]
        public int? VeterinarianId { get; set; }

        [Required(ErrorMessage = "Randevu tarih ve saatini seçiniz.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Randevu Tarihi ve Saati")]
        public DateTime? AppointmentDate { get; set; }

        [BindNever]
        public List<SelectListItem> Pets { get; set; } = [];

        [BindNever]
        public List<SelectListItem> Services { get; set; } = [];

        [BindNever]
        public List<SelectListItem> Veterinarians { get; set; } = [];
    }
}
