using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class ExaminationNoteViewModel
    {
        [BindNever]
        public int AppointmentId { get; set; }

        [Display(Name = "Muayene Notu")]
        [DataType(DataType.MultilineText)]
        public string? ExaminationNote { get; set; }

        [BindNever]
        public string PetName { get; set; } = string.Empty;
        [BindNever]
        public string ServiceName { get; set; } = string.Empty;
        [BindNever]
        public DateTime AppointmentDate { get; set; }
    }
}
