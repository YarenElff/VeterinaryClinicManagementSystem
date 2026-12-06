using Microsoft.AspNetCore.Mvc.ModelBinding;
using VeterinaryClinicManagementSystem.Models;

namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class VeterinarianSpecializationsViewModel
    {
        public int Id { get; set; }
        public List<int> SelectedSpecializationIds { get; set; } = [];

        [BindNever]
        public string VeterinarianName { get; set; } = string.Empty;

        [BindNever]
        public List<Specialization> AvailableSpecializations { get; set; } = [];
    }
}
