using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.Models;
using VeterinaryClinicManagementSystem.ViewModels;

namespace VeterinaryClinicManagementSystem.Services
{
    public class VeterinarianAvailabilityService
    {
        private readonly ApplicationDbContext _context;

        public VeterinarianAvailabilityService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<VeterinarianAvailabilityListItemViewModel>> GetAllAsync()
        {
            return await _context.VeterinarianAvailabilities
                .AsNoTracking()
                .OrderBy(availability => availability.VeterinarianId)
                .ThenBy(availability => availability.Day)
                .ThenBy(availability => availability.StartTime)
                .Select(availability => new VeterinarianAvailabilityListItemViewModel
                {
                    Id = availability.Id,
                    VeterinarianId = availability.VeterinarianId,
                    VeterinarianName = $"{availability.Veterinarian.ApplicationUser.FirstName} {availability.Veterinarian.ApplicationUser.LastName}",
                    Day = availability.Day,
                    StartTime = availability.StartTime,
                    EndTime = availability.EndTime
                })
                .ToListAsync();
        }

        public async Task<VeterinarianAvailability?> GetByIdAsync(int id)
        {
            return await _context.VeterinarianAvailabilities
                .Include(availability => availability.Veterinarian)
                    .ThenInclude(veterinarian => veterinarian.ApplicationUser)
                .FirstOrDefaultAsync(availability => availability.Id == id);
        }

        public async Task<List<SelectListItem>> GetVeterinarianOptionsAsync()
        {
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

            return veterinarians.Select(veterinarian => new SelectListItem
            {
                Value = veterinarian.Id.ToString(CultureInfo.InvariantCulture),
                Text = $"{veterinarian.FirstName} {veterinarian.LastName}"
            }).ToList();
        }

        public async Task<(bool Found, string? Error)> SaveAsync(
            int? id, VeterinarianAvailabilityCreateViewModel model)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var availability = id.HasValue
                ? await _context.VeterinarianAvailabilities.FindAsync(id.Value)
                : new VeterinarianAvailability();

            if (availability == null)
            {
                return (false, null);
            }

            if (!model.VeterinarianId.HasValue ||
                !await _context.Veterinarians.AnyAsync(
                    veterinarian => veterinarian.Id == model.VeterinarianId.Value))
            {
                return (true, "Seçilen veteriner bulunamadı.");
            }

            if (!model.Day.HasValue || !Enum.IsDefined(model.Day.Value))
            {
                return (true, "Geçerli bir gün seçiniz.");
            }

            if (!model.StartTime.HasValue || !model.EndTime.HasValue ||
                model.StartTime.Value >= model.EndTime.Value)
            {
                return (true, "Başlangıç saati bitiş saatinden önce olmalıdır.");
            }

            var hasOverlap = await _context.VeterinarianAvailabilities
                .AnyAsync(existing =>
                    existing.VeterinarianId == model.VeterinarianId.Value &&
                    existing.Day == model.Day.Value &&
                    existing.Id != id &&
                    model.StartTime.Value < existing.EndTime &&
                    existing.StartTime < model.EndTime.Value);

            if (hasOverlap)
            {
                return (true, "Bu veterinerin seçilen gündeki saat aralığı başka bir müsaitlikle çakışıyor.");
            }

            availability.VeterinarianId = model.VeterinarianId.Value;
            availability.Day = model.Day.Value;
            availability.StartTime = model.StartTime.Value;
            availability.EndTime = model.EndTime.Value;

            if (!id.HasValue)
            {
                _context.VeterinarianAvailabilities.Add(availability);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return (true, null);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var availability = await _context.VeterinarianAvailabilities.FindAsync(id);
            if (availability == null)
            {
                return false;
            }

            _context.VeterinarianAvailabilities.Remove(availability);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
