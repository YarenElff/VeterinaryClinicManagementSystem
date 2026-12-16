using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.Models;
using VeterinaryClinicManagementSystem.ViewModels;

namespace VeterinaryClinicManagementSystem.Services
{
    public class AppointmentService
    {
        private static readonly AppointmentStatus[] BlockingStatuses =
        [
            AppointmentStatus.Pending,
            AppointmentStatus.Approved,
            AppointmentStatus.Completed
        ];

        private readonly ApplicationDbContext _context;
        private readonly PetService _petService;

        public AppointmentService(ApplicationDbContext context, PetService petService)
        {
            _context = context;
            _petService = petService;
        }

        public async Task<List<AppointmentListItemViewModel>> GetForOwnerAsync(string ownerId)
        {
            return await _context.Appointments
                .AsNoTracking()
                .Where(appointment => appointment.Pet.OwnerId == ownerId)
                .OrderByDescending(appointment => appointment.AppointmentDate)
                .Select(appointment => new AppointmentListItemViewModel
                {
                    Id = appointment.Id,
                    PetName = appointment.Pet.Name,
                    ServiceName = appointment.Service.Name,
                    VeterinarianName = $"{appointment.Veterinarian.ApplicationUser.FirstName} {appointment.Veterinarian.ApplicationUser.LastName}",
                    AppointmentDate = appointment.AppointmentDate,
                    DurationMinutes = appointment.DurationMinutes,
                    Price = appointment.Price,
                    Status = appointment.Status
                })
                .ToListAsync();
        }

        public async Task<List<AppointmentManagementListItemViewModel>> GetForManagementAsync(
            string applicationUserId, bool isAdmin)
        {
            var appointments = _context.Appointments.AsNoTracking();
            if (!isAdmin)
            {
                appointments = appointments.Where(appointment =>
                    appointment.Veterinarian.ApplicationUserId == applicationUserId);
            }

            return await appointments
                .OrderByDescending(appointment => appointment.AppointmentDate)
                .Select(appointment => new AppointmentManagementListItemViewModel
                {
                    Id = appointment.Id,
                    PetName = appointment.Pet.Name,
                    OwnerName = $"{appointment.Pet.Owner.FirstName} {appointment.Pet.Owner.LastName}",
                    VeterinarianName = $"{appointment.Veterinarian.ApplicationUser.FirstName} {appointment.Veterinarian.ApplicationUser.LastName}",
                    ServiceName = appointment.Service.Name,
                    AppointmentDate = appointment.AppointmentDate,
                    DurationMinutes = appointment.DurationMinutes,
                    Price = appointment.Price,
                    Status = appointment.Status,
                    ExaminationNote = isAdmin ? null : appointment.ExaminationNote,
                    CanEditNote = !isAdmin && appointment.Status == AppointmentStatus.Completed
                })
                .ToListAsync();
        }

        public async Task<(bool Found, bool Forbidden, bool InvalidState)> DecideAsync(
            int appointmentId, string applicationUserId, bool isAdmin, AppointmentStatus decision)
        {
            if (decision is not (AppointmentStatus.Approved or AppointmentStatus.Rejected))
            {
                return (true, false, true);
            }

            var appointment = await _context.Appointments
                .Include(item => item.Veterinarian)
                .FirstOrDefaultAsync(item => item.Id == appointmentId);

            if (appointment == null)
            {
                return (false, false, false);
            }

            if (!isAdmin && appointment.Veterinarian.ApplicationUserId != applicationUserId)
            {
                return (true, true, false);
            }

            if (appointment.Status != AppointmentStatus.Pending)
            {
                return (true, false, true);
            }

            appointment.Status = decision;
            await _context.SaveChangesAsync();
            return (true, false, false);
        }

        public async Task<(bool Found, bool InvalidState, ExaminationNoteViewModel? Model)>
            GetExaminationNoteAsync(int appointmentId, string veterinarianUserId)
        {
            var appointment = await _context.Appointments
                .AsNoTracking()
                .Where(item => item.Id == appointmentId &&
                    item.Veterinarian.ApplicationUserId == veterinarianUserId)
                .Select(item => new ExaminationNoteViewModel
                {
                    AppointmentId = item.Id,
                    ExaminationNote = item.ExaminationNote,
                    PetName = item.Pet.Name,
                    ServiceName = item.Service.Name,
                    AppointmentDate = item.AppointmentDate
                })
                .FirstOrDefaultAsync();

            if (appointment == null)
            {
                return (false, false, null);
            }

            var isCompleted = await _context.Appointments
                .AnyAsync(item => item.Id == appointmentId &&
                    item.Veterinarian.ApplicationUserId == veterinarianUserId &&
                    item.Status == AppointmentStatus.Completed);
            return isCompleted
                ? (true, false, appointment)
                : (true, true, null);
        }

        public async Task<(bool Found, bool InvalidState)> SaveExaminationNoteAsync(
            int appointmentId, string veterinarianUserId, string? examinationNote)
        {
            var appointment = await _context.Appointments
                .Include(item => item.Veterinarian)
                .FirstOrDefaultAsync(item => item.Id == appointmentId &&
                    item.Veterinarian.ApplicationUserId == veterinarianUserId);

            if (appointment == null)
            {
                return (false, false);
            }

            if (appointment.Status != AppointmentStatus.Completed)
            {
                return (true, true);
            }

            appointment.ExaminationNote = examinationNote?.Trim();
            await _context.SaveChangesAsync();
            return (true, false);
        }

        public async Task<AppointmentCreateViewModel> GetCreateViewModelAsync(string ownerId)
        {
            var pets = await _petService.GetForOwnerAsync(ownerId);
            var services = await _context.Services
                .AsNoTracking()
                .OrderBy(service => service.Name)
                .Select(service => new { service.Id, service.Name })
                .ToListAsync();
            var veterinarians = await _context.Veterinarians
                .AsNoTracking()
                .OrderBy(veterinarian => veterinarian.ApplicationUser.FirstName)
                .ThenBy(veterinarian => veterinarian.ApplicationUser.LastName)
                .Select(veterinarian => new
                {
                    veterinarian.Id,
                    veterinarian.ApplicationUser.FirstName,
                    veterinarian.ApplicationUser.LastName
                })
                .ToListAsync();

            return new AppointmentCreateViewModel
            {
                Pets = pets.Select(pet => new SelectListItem
                {
                    Value = pet.Id.ToString(CultureInfo.InvariantCulture),
                    Text = pet.Name
                }).ToList(),
                Services = services.Select(service => new SelectListItem
                {
                    Value = service.Id.ToString(CultureInfo.InvariantCulture),
                    Text = service.Name
                }).ToList(),
                Veterinarians = veterinarians.Select(veterinarian => new SelectListItem
                {
                    Value = veterinarian.Id.ToString(CultureInfo.InvariantCulture),
                    Text = $"{veterinarian.FirstName} {veterinarian.LastName}"
                }).ToList()
            };
        }

        public async Task<bool> OwnsPetAsync(int petId, string ownerId)
        {
            return await _petService.GetByOwnerAsync(petId, ownerId) != null;
        }

        public async Task<List<AvailableAppointmentSlot>> GetAvailableSlotsAsync(
            DateOnly date, int serviceId, int? veterinarianId = null)
        {
            var service = await _context.Services.AsNoTracking()
                .Where(item => item.Id == serviceId && item.DurationMinutes > 0)
                .Select(item => new { item.DurationMinutes })
                .FirstOrDefaultAsync();
            if (service == null || date < DateOnly.FromDateTime(DateTime.Today))
            {
                return [];
            }

            var day = date.DayOfWeek;
            var openingHours = await _context.ClinicWorkingHours.AsNoTracking()
                .Where(item => item.Day == day)
                .Select(item => new { item.OpeningTime, item.ClosingTime })
                .ToListAsync();
            var veterinarians = await _context.VeterinarianAvailabilities.AsNoTracking()
                .Where(item => item.Day == day &&
                    (!veterinarianId.HasValue || item.VeterinarianId == veterinarianId.Value))
                .Select(item => new
                {
                    item.VeterinarianId,
                    item.StartTime,
                    item.EndTime,
                    Name = $"{item.Veterinarian.ApplicationUser.FirstName} {item.Veterinarian.ApplicationUser.LastName}"
                })
                .ToListAsync();
            var canProvide = await _context.VeterinarianServices.AsNoTracking()
                .Where(item => item.ServiceId == serviceId)
                .Select(item => item.VeterinarianId)
                .ToListAsync();
            var matchingVeterinarians = veterinarians
                .Where(item => canProvide.Contains(item.VeterinarianId))
                .ToList();
            var dayStart = date.ToDateTime(TimeOnly.MinValue);
            var dayEnd = dayStart.AddDays(1);
            var appointments = await _context.Appointments.AsNoTracking()
                .Where(item => item.AppointmentDate < dayEnd &&
                    item.AppointmentDate.AddMinutes(item.DurationMinutes) > dayStart &&
                    BlockingStatuses.Contains(item.Status))
                .Select(item => new
                {
                    item.VeterinarianId,
                    item.AppointmentDate,
                    item.DurationMinutes
                })
                .ToListAsync();

            var result = new List<AvailableAppointmentSlot>();
            foreach (var availability in matchingVeterinarians)
            {
                foreach (var clinicHours in openingHours)
                {
                    var earliest = availability.StartTime > clinicHours.OpeningTime
                        ? availability.StartTime : clinicHours.OpeningTime;
                    var latest = availability.EndTime < clinicHours.ClosingTime
                        ? availability.EndTime : clinicHours.ClosingTime;
                    // Candidate slots follow the existing UI's 30-minute appointment increments.
                    var intervalTicks = TimeSpan.TicksPerMinute * 30;
                    var firstSlotTicks = ((earliest.Ticks + intervalTicks - 1) / intervalTicks) * intervalTicks;
                    if (firstSlotTicks > TimeOnly.MaxValue.Ticks)
                    {
                        continue;
                    }
                    var slot = new TimeOnly(firstSlotTicks);
                    while (slot.AddMinutes(service.DurationMinutes) <= latest)
                    {
                        var start = date.ToDateTime(slot);
                        var end = start.AddMinutes(service.DurationMinutes);
                        if (start > DateTime.Now && !appointments.Any(item =>
                                item.VeterinarianId == availability.VeterinarianId &&
                                item.AppointmentDate < end &&
                                item.AppointmentDate.AddMinutes(item.DurationMinutes) > start))
                        {
                            result.Add(new AvailableAppointmentSlot(
                                availability.VeterinarianId, availability.Name, start));
                        }
                        slot = slot.AddMinutes(30);
                    }
                }
            }

            return result.OrderBy(item => item.Start).ThenBy(item => item.VeterinarianName).ToList();
        }

        public async Task<(bool PetFound, string? Error)> CreateAsync(
            string ownerId, AppointmentCreateViewModel model)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var pet = await _context.Pets
                .FirstOrDefaultAsync(pet =>
                    pet.Id == model.PetId && pet.OwnerId == ownerId);

            if (pet == null)
            {
                return (false, null);
            }

            var service = await _context.Services
                .FirstOrDefaultAsync(service => service.Id == model.ServiceId);

            if (service == null)
            {
                return (true, "Seçilen hizmet bulunamadı.");
            }

            if (service.DurationMinutes <= 0)
            {
                return (true, "Seçilen hizmetin süresi geçersiz.");
            }

            var veterinarianExists = await _context.Veterinarians
                .AnyAsync(veterinarian => veterinarian.Id == model.VeterinarianId);

            if (!veterinarianExists)
            {
                return (true, "Seçilen veteriner bulunamadı.");
            }

            var canProvideService = await _context.VeterinarianServices
                .AnyAsync(assignment =>
                    assignment.VeterinarianId == model.VeterinarianId &&
                    assignment.ServiceId == service.Id);

            if (!canProvideService)
            {
                return (true, "Seçilen veteriner bu hizmeti veremiyor.");
            }

            if (!model.AppointmentDate.HasValue)
            {
                return (true, "Randevu tarih ve saatini seçiniz.");
            }

            var appointmentStart = model.AppointmentDate.Value;
            if (appointmentStart <= DateTime.Now)
            {
                return (true, "Geçmiş tarih ve saatlere randevu alınamaz.");
            }

            var appointmentEnd = appointmentStart.AddMinutes(service.DurationMinutes);
            if (appointmentEnd.Date != appointmentStart.Date)
            {
                return (true, "Randevu aynı gün içinde tamamlanmalıdır.");
            }

            var day = appointmentStart.DayOfWeek;
            var startTime = TimeOnly.FromDateTime(appointmentStart);
            var endTime = TimeOnly.FromDateTime(appointmentEnd);

            var clinicIsOpen = await _context.ClinicWorkingHours
                .AnyAsync(hours =>
                    hours.Day == day &&
                    hours.OpeningTime <= startTime &&
                    endTime <= hours.ClosingTime);

            if (!clinicIsOpen)
            {
                return (true, "Randevu süresi klinik çalışma saatleri içinde değil.");
            }

            var veterinarianIsAvailable = await _context.VeterinarianAvailabilities
                .AnyAsync(availability =>
                    availability.VeterinarianId == model.VeterinarianId &&
                    availability.Day == day &&
                    availability.StartTime <= startTime &&
                    endTime <= availability.EndTime);

            if (!veterinarianIsAvailable)
            {
                return (true, "Randevu süresi veterinerin müsaitlik aralığı içinde değil.");
            }

            var otherAppointments = await _context.Appointments
                .AsNoTracking()
                .Where(appointment =>
                    appointment.VeterinarianId == model.VeterinarianId &&
                    BlockingStatuses.Contains(appointment.Status) &&
                    appointment.AppointmentDate < appointmentEnd)
                .Select(appointment => new
                {
                    appointment.AppointmentDate,
                    appointment.DurationMinutes
                })
                .ToListAsync();

            var hasConflict = otherAppointments.Any(appointment =>
                appointment.AppointmentDate < appointmentEnd &&
                appointment.AppointmentDate.AddMinutes(appointment.DurationMinutes) > appointmentStart);

            if (hasConflict)
            {
                return (true, "Seçilen veterinerin bu saat aralığında başka bir randevusu var.");
            }

            _context.Appointments.Add(new Appointment
            {
                PetId = pet.Id,
                VeterinarianId = model.VeterinarianId!.Value,
                ServiceId = service.Id,
                AppointmentDate = appointmentStart,
                DurationMinutes = service.DurationMinutes,
                Price = service.Price,
                Status = AppointmentStatus.Pending,
                ExaminationNote = null
            });

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return (true, null);
        }
    }

    public sealed record AvailableAppointmentSlot(
        int VeterinarianId, string VeterinarianName, DateTime Start);
}
