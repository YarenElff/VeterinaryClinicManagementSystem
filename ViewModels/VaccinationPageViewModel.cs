namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class VaccinationPageViewModel
    {
        public int PetId { get; set; }
        public string PetName { get; set; } = string.Empty;
        public List<VaccinationListItemViewModel> Vaccinations { get; set; } = [];
    }
}
