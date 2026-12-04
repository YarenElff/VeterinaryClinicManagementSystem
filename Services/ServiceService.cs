using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.Models;

namespace VeterinaryClinicManagementSystem.Services
{
    public class ServiceService
    {
        private readonly ApplicationDbContext _context;

        public ServiceService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Service>> GetAllAsync()
        {
            return await _context.Services.ToListAsync();
        }

        public async Task CreateAsync(Service service)
        {
            _context.Services.Add(service);
            await _context.SaveChangesAsync();
        }

        public async Task<Service?> GetByIdAsync(int id)
        {
            return await _context.Services.FindAsync(id);
        }

        public async Task<bool> UpdateAsync(Service service)
        {
            var existingService = await _context.Services
                .FindAsync(service.Id);

            if (existingService == null)
            {
                return false;
            }

            existingService.Name = service.Name;
            existingService.DurationMinutes = service.DurationMinutes;
            existingService.Price = service.Price;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<string?> DeleteAsync(int id)
        {
            var service = await _context.Services.FindAsync(id);

            if (service == null)
            {
                return "Hizmet bulunamadı.";
            }

            var hasAppointments = await _context.Appointments
                .AnyAsync(a => a.ServiceId == id);

            if (hasAppointments)
            {
                return "Bu hizmete bağlı randevular bulunduğu için hizmet silinemez.";
            }

            var hasVeterinarians = await _context.VeterinarianServices
                .AnyAsync(vs => vs.ServiceId == id);

            if (hasVeterinarians)
            {
                return "Bu hizmet veteriner hekimlerle eşleştirildiği için silinemez.";
            }

            _context.Services.Remove(service);

            await _context.SaveChangesAsync();

            return null;
        }
    }
}