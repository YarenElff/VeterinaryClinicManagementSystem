namespace VeterinaryClinicManagementSystem.ViewModels
{
    public class VeterinarianAvailabilityListItemViewModel
    {
        public int Id { get; set; }
        public int VeterinarianId { get; set; }
        public string VeterinarianName { get; set; } = string.Empty;
        public DayOfWeek Day { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
    }
}
