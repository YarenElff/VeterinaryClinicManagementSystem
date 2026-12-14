using VeterinaryClinicManagementSystem.Models;

namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class AppointmentManagementListItemViewModel
    {
        public int Id { get; set; }
        public string PetName { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public string VeterinarianName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public AppointmentStatus Status { get; set; }
        public string? ExaminationNote { get; set; }
        public bool CanEditNote { get; set; }

        public string StatusText => Status switch
        {
            AppointmentStatus.Pending => "Bekliyor",
            AppointmentStatus.Approved => "Onaylandı",
            AppointmentStatus.Rejected => "Reddedildi",
            AppointmentStatus.Completed => "Tamamlandı",
            _ => "Bilinmiyor"
        };
    }
}
