using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.Models;

namespace VeterinaryClinicManagementSystem.Services
{
    public class ClinicWorkingHoursService
    {
        private readonly ApplicationDbContext _context;

        public ClinicWorkingHoursService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ClinicWorkingHour>> GetAllAsync()
        {
            return await _context.ClinicWorkingHours
                .OrderBy(hour => hour.Day == DayOfWeek.Sunday ? 7 : (int)hour.Day)
                .ToListAsync();
        }

        public async Task<ClinicWorkingHour?> GetByIdAsync(int id)
        {
            return await _context.ClinicWorkingHours.FindAsync(id);
        }

        public async Task<(bool Found, string? Error)> SaveAsync(
            int? id, DayOfWeek day, TimeOnly openingTime, TimeOnly closingTime)
        {
            // SQLite yazma işlemi, gün kontrolünü ve kaydı aynı işlemde sıralar.
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var workingHour = id.HasValue ? await GetByIdAsync(id.Value) : new ClinicWorkingHour();
            if (workingHour == null)
            {
                return (false, null);
            }

            if (!Enum.IsDefined(day))
            {
                return (true, "Geçerli bir gün seçiniz.");
            }

            if (openingTime >= closingTime)
            {
                return (true, "Açılış saati kapanış saatinden önce olmalıdır.");
            }

            var dayExists = await _context.ClinicWorkingHours
                .AnyAsync(hour => hour.Day == day && hour.Id != id);
            if (dayExists)
            {
                return (true, "Bu gün için zaten bir çalışma aralığı tanımlanmış.");
            }

            workingHour.Day = day;
            workingHour.OpeningTime = openingTime;
            workingHour.ClosingTime = closingTime;

            if (!id.HasValue)
            {
                _context.ClinicWorkingHours.Add(workingHour);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, null);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var workingHour = await GetByIdAsync(id);
            if (workingHour == null)
            {
                return false;
            }

            _context.ClinicWorkingHours.Remove(workingHour);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
