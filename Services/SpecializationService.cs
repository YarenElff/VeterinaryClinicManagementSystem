using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.Models;

namespace VeterinaryClinicManagementSystem.Services
{
    public class SpecializationService
    {
        private readonly ApplicationDbContext _context;

        public SpecializationService(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Specialization>> GetAllAsync()
        {
            return await _context.Specializations
                .ToListAsync();
        }

        public async Task CreateAsync(Specialization specialization)
        {
            _context.Specializations.Add(specialization);

            await _context.SaveChangesAsync();
        }

        public async Task<Specialization?> GetByIdAsync(int id)
        {
            return await _context.Specializations.FindAsync(id);
        }

        public async Task<bool> UpdateAsync(
        Specialization specialization)
        {
            var existingSpecialization = await _context
                .Specializations.FindAsync(specialization.Id);

            if (existingSpecialization == null)
            {
                return false;
            }

            existingSpecialization.Name = specialization.Name;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}