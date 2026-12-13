namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class VaccinationListItemViewModel
    {
        public int Id { get; set; }
        public string VaccineName { get; set; } = string.Empty;
        public DateOnly VaccinationDate { get; set; }
        public DateOnly NextDoseDate { get; set; }
    }
}
