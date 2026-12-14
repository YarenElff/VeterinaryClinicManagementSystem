namespace VeterinaryClinicManagementSystem.DTOs
{
    public class VaccinationDto
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public string VaccineName { get; set; } = string.Empty;
        public DateOnly VaccinationDate { get; set; }
        public DateOnly NextDoseDate { get; set; }
    }
}
