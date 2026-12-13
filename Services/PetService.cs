using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.Models;
using VeterinaryClinicManagementSystem.ViewModels;

namespace VeterinaryClinicManagementSystem.Services
{
    public class PetService
    {
        private readonly ApplicationDbContext _context;

        public PetService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<PetListItemViewModel>> GetForOwnerAsync(string ownerId)
        {
            return await _context.Pets
                .Where(pet => pet.OwnerId == ownerId)
                .OrderBy(pet => pet.Name)
                .Select(pet => new PetListItemViewModel
                {
                    Id = pet.Id,
                    Name = pet.Name,
                    Species = pet.Species,
                    Breed = pet.Breed,
                    BirthDate = pet.BirthDate,
                    Weight = pet.Weight
                })
                .ToListAsync();
        }

        public async Task<Pet?> GetByOwnerAsync(int id, string ownerId)
        {
            return await _context.Pets
                .AsNoTracking()
                .FirstOrDefaultAsync(pet => pet.Id == id && pet.OwnerId == ownerId);
        }

        public async Task CreateAsync(PetFormViewModel model, string ownerId)
        {
            var pet = new Pet
            {
                Name = model.Name.Trim(),
                Species = model.Species.Trim(),
                Breed = model.Breed.Trim(),
                BirthDate = model.BirthDate!.Value,
                Weight = model.Weight!.Value,
                OwnerId = ownerId
            };

            _context.Pets.Add(pet);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(int id, string ownerId, PetFormViewModel model)
        {
            var pet = await _context.Pets
                .FirstOrDefaultAsync(pet => pet.Id == id && pet.OwnerId == ownerId);

            if (pet == null)
            {
                return false;
            }

            pet.Name = model.Name.Trim();
            pet.Species = model.Species.Trim();
            pet.Breed = model.Breed.Trim();
            pet.BirthDate = model.BirthDate!.Value;
            pet.Weight = model.Weight!.Value;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(bool Found, bool Deleted)> DeleteAsync(int id, string ownerId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            var pet = await _context.Pets
                .FirstOrDefaultAsync(pet => pet.Id == id && pet.OwnerId == ownerId);

            if (pet == null)
            {
                return (false, false);
            }

            var hasVaccinations = await _context.Vaccinations
                .AnyAsync(vaccination => vaccination.PetId == id);
            var hasAppointments = await _context.Appointments
                .AnyAsync(appointment => appointment.PetId == id);

            if (hasVaccinations || hasAppointments)
            {
                return (true, false);
            }

            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (true, true);
        }
    }
}
