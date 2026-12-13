namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class PetListItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public string Breed { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public decimal Weight { get; set; }
    }
}
