using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.Models;
using VeterinaryClinicManagementSystem.ViewModels;

namespace VeterinaryClinicManagementSystem.Services
{
    public class VaccinationService
    {
        private readonly ApplicationDbContext _context;

        public VaccinationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<VaccinationPageViewModel?> GetForPetAsync(int petId, string ownerId)
        {
            var pet = await _context.Pets
                .AsNoTracking()
                .Where(pet => pet.Id == petId && pet.OwnerId == ownerId)
                .Select(pet => new { pet.Id, pet.Name })
                .FirstOrDefaultAsync();

            if (pet == null)
            {
                return null;
            }

            var vaccinations = await _context.Vaccinations
                .AsNoTracking()
                .Where(vaccination => vaccination.PetId == petId)
                .OrderByDescending(vaccination => vaccination.VaccinationDate)
                .Select(vaccination => new VaccinationListItemViewModel
                {
                    Id = vaccination.Id,
                    VaccineName = vaccination.VaccineName,
                    VaccinationDate = vaccination.VaccinationDate,
                    NextDoseDate = vaccination.NextDoseDate
                })
                .ToListAsync();

            return new VaccinationPageViewModel
            {
                PetId = pet.Id,
                PetName = pet.Name,
                Vaccinations = vaccinations
            };
        }

        public async Task<Vaccination?> GetByOwnerAsync(int petId, int id, string ownerId)
        {
            return await _context.Vaccinations
                .AsNoTracking()
                .Include(vaccination => vaccination.Pet)
                .FirstOrDefaultAsync(vaccination =>
                    vaccination.Id == id &&
                    vaccination.PetId == petId &&
                    vaccination.Pet.OwnerId == ownerId);
        }

        public async Task<bool> CreateAsync(
            int petId, string ownerId, VaccinationFormViewModel model)
        {
            var ownsPet = await _context.Pets
                .AnyAsync(pet => pet.Id == petId && pet.OwnerId == ownerId);

            if (!ownsPet)
            {
                return false;
            }

            _context.Vaccinations.Add(new Vaccination
            {
                PetId = petId,
                VaccineName = model.VaccineName.Trim(),
                VaccinationDate = model.VaccinationDate!.Value,
                NextDoseDate = model.NextDoseDate!.Value
            });

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int?> CreateAndGetIdAsync(
            int petId, string ownerId, VaccinationFormViewModel model)
        {
            var ownsPet = await _context.Pets
                .AnyAsync(pet => pet.Id == petId && pet.OwnerId == ownerId);

            if (!ownsPet)
            {
                return null;
            }

            var vaccination = new Vaccination
            {
                PetId = petId,
                VaccineName = model.VaccineName.Trim(),
                VaccinationDate = model.VaccinationDate!.Value,
                NextDoseDate = model.NextDoseDate!.Value
            };

            _context.Vaccinations.Add(vaccination);
            await _context.SaveChangesAsync();
            return vaccination.Id;
        }

        public async Task<bool> UpdateAsync(
            int petId, int id, string ownerId, VaccinationFormViewModel model)
        {
            var vaccination = await _context.Vaccinations
                .FirstOrDefaultAsync(vaccination =>
                    vaccination.Id == id &&
                    vaccination.PetId == petId &&
                    vaccination.Pet.OwnerId == ownerId);

            if (vaccination == null)
            {
                return false;
            }

            vaccination.VaccineName = model.VaccineName.Trim();
            vaccination.VaccinationDate = model.VaccinationDate!.Value;
            vaccination.NextDoseDate = model.NextDoseDate!.Value;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int petId, int id, string ownerId)
        {
            var vaccination = await _context.Vaccinations
                .FirstOrDefaultAsync(vaccination =>
                    vaccination.Id == id &&
                    vaccination.PetId == petId &&
                    vaccination.Pet.OwnerId == ownerId);

            if (vaccination == null)
            {
                return false;
            }

            _context.Vaccinations.Remove(vaccination);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
