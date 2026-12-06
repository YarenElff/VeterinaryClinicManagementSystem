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

        public async Task<string?> DeleteAsync(int id)
        {
            var specialization = await _context.Specializations.FindAsync(id);

            if (specialization == null)
            {
                return "Uzmanlık alanı bulunamadı.";
            }

            var hasVeterinarians = await _context.VeterinarianSpecializations
                .AnyAsync(vs => vs.SpecializationId == id);

            if (hasVeterinarians)
            {
                return "Bu uzmanlık alanı veteriner hekimlere atandığı için silinemez.";
            }

            _context.Specializations.Remove(specialization);

            try
            {
                await _context.SaveChangesAsync();
                return null;
            }
            catch (DbUpdateException)
            {
                return "İlişkili kayıtlar veya veritabanı hatası nedeniyle uzmanlık alanı silinemedi.";
            }
        }
    }
}