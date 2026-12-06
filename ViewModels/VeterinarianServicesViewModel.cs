using Microsoft.AspNetCore.Mvc.ModelBinding;
using VeterinaryClinicManagementSystem.Models;

namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class VeterinarianServicesViewModel
    {
        public int Id { get; set; }
        public List<int> SelectedServiceIds { get; set; } = [];

        [BindNever]
        public string VeterinarianName { get; set; } = string.Empty;

        [BindNever]
        public List<Service> AvailableServices { get; set; } = [];
    }
}
