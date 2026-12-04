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
    }
}