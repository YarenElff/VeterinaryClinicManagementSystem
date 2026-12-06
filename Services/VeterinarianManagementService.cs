using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using VeterinaryClinicManagementSystem.Data;
using VeterinaryClinicManagementSystem.Models;
using VeterinaryClinicManagementSystem.ViewModels;
using Microsoft.Extensions.Configuration;

namespace VeterinaryClinicManagementSystem.Services
{
    public class VeterinarianManagementService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;

        public VeterinarianManagementService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
        {
            _context = context;
            _userManager = userManager;
            _configuration = configuration;
        }

        public async Task<List<Veterinarian>> GetAllAsync()
        {
            return await _context.Veterinarians
                .Include(v => v.ApplicationUser)
                .ToListAsync();
        }

        public async Task<Veterinarian?> GetByIdAsync(int id)
        {
            return await _context.Veterinarians
                .Include(v => v.ApplicationUser)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<VeterinarianSpecializationsViewModel?> GetSpecializationsAsync(int id)
        {
            var veterinarian = await GetByIdAsync(id);

            if (veterinarian == null)
            {
                return null;
            }

            return new VeterinarianSpecializationsViewModel
            {
                Id = veterinarian.Id,
                VeterinarianName = $"{veterinarian.ApplicationUser.FirstName} {veterinarian.ApplicationUser.LastName}",
                AvailableSpecializations = await _context.Specializations
                    .OrderBy(s => s.Name)
                    .ToListAsync(),
                SelectedSpecializationIds = await _context.VeterinarianSpecializations
                    .Where(vs => vs.VeterinarianId == id)
                    .Select(vs => vs.SpecializationId)
                    .ToListAsync()
            };
        }

        public async Task<string?> UpdateSpecializationsAsync(
            int id, IEnumerable<int> specializationIds)
        {
            var selectedIds = specializationIds.ToHashSet();

            await using var transaction = await _context.Database.BeginTransactionAsync();

            if (!await _context.Veterinarians.AnyAsync(v => v.Id == id))
            {
                return "Veteriner bulunamadı.";
            }

            var validCount = await _context.Specializations
                .CountAsync(s => selectedIds.Contains(s.Id));

            if (validCount != selectedIds.Count)
            {
                return "Seçilen uzmanlık alanlarından en az biri geçersiz.";
            }

            var currentAssignments = await _context.VeterinarianSpecializations
                .Where(vs => vs.VeterinarianId == id)
                .ToListAsync();

            var currentIds = currentAssignments.Select(vs => vs.SpecializationId).ToHashSet();

            _context.VeterinarianSpecializations.RemoveRange(
                currentAssignments.Where(vs => !selectedIds.Contains(vs.SpecializationId)));

            _context.VeterinarianSpecializations.AddRange(
                selectedIds.Except(currentIds).Select(specializationId => new VeterinarianSpecialization
                {
                    VeterinarianId = id,
                    SpecializationId = specializationId
                }));

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return null;
        }

        public async Task<VeterinarianServicesViewModel?> GetServicesAsync(int id)
        {
            var veterinarian = await GetByIdAsync(id);

            if (veterinarian == null)
            {
                return null;
            }

            return new VeterinarianServicesViewModel
            {
                Id = veterinarian.Id,
                VeterinarianName = $"{veterinarian.ApplicationUser.FirstName} {veterinarian.ApplicationUser.LastName}",
                AvailableServices = await _context.Services
                    .OrderBy(s => s.Name)
                    .ToListAsync(),
                SelectedServiceIds = await _context.VeterinarianServices
                    .Where(vs => vs.VeterinarianId == id)
                    .Select(vs => vs.ServiceId)
                    .ToListAsync()
            };
        }

        public async Task<string?> UpdateServicesAsync(
            int id, IEnumerable<int> serviceIds)
        {
            var selectedIds = serviceIds.ToHashSet();

            await using var transaction = await _context.Database.BeginTransactionAsync();

            if (!await _context.Veterinarians.AnyAsync(v => v.Id == id))
            {
                return "Veteriner bulunamadı.";
            }

            var validCount = await _context.Services
                .CountAsync(s => selectedIds.Contains(s.Id));

            if (validCount != selectedIds.Count)
            {
                return "Seçilen hizmetlerden en az biri geçersiz.";
            }

            var currentAssignments = await _context.VeterinarianServices
                .Where(vs => vs.VeterinarianId == id)
                .ToListAsync();

            var currentIds = currentAssignments.Select(vs => vs.ServiceId).ToHashSet();

            _context.VeterinarianServices.RemoveRange(
                currentAssignments.Where(vs => !selectedIds.Contains(vs.ServiceId)));

            _context.VeterinarianServices.AddRange(
                selectedIds.Except(currentIds).Select(serviceId => new VeterinarianService
                {
                    VeterinarianId = id,
                    ServiceId = serviceId
                }));

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return null;
        }

        public async Task<IdentityResult> CreateAsync(
        VeterinarianCreateViewModel model)
        {
            var adminEmail = _configuration["Admin:Email"];

            if (string.Equals(model.Email, adminEmail,
                StringComparison.OrdinalIgnoreCase))
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Bu e-posta adresi admin hesabına ayrılmıştır."
                });
            }

            var existingUser = await _userManager.FindByEmailAsync(model.Email);

            if (existingUser != null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Bu e-posta adresi zaten kullanılmaktadır."
                });
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var user = new ApplicationUser
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                UserName = model.Email
            };

            var createResult = await _userManager.CreateAsync(
                user, model.Password);

            if (!createResult.Succeeded)
            {
                return createResult;
            }

            var roleResult = await _userManager.AddToRoleAsync(
                user, "Veteriner");

            if (!roleResult.Succeeded)
            {
                return roleResult;
            }

            var veterinarian = new Veterinarian
            {
                ApplicationUserId = user.Id
            };

            _context.Veterinarians.Add(veterinarian);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return IdentityResult.Success;
        }

        public async Task<IdentityResult> UpdateAsync(
        VeterinarianEditViewModel model)
        {
            var veterinarian = await GetByIdAsync(model.Id);

            if (veterinarian == null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Veteriner bulunamadı."
                });
            }

            var adminEmail = _configuration["Admin:Email"];

            if (string.Equals(model.Email, adminEmail,
                StringComparison.OrdinalIgnoreCase))
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Bu e-posta adresi admin hesabına ayrılmıştır."
                });
            }

            var user = veterinarian.ApplicationUser;

            var existingUser = await _userManager
                .FindByEmailAsync(model.Email);

            if (existingUser != null && existingUser.Id != user.Id)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "Bu e-posta adresi zaten kullanılmaktadır."
                });
            }

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;

            if (user.Email != model.Email)
            {
                user.Email = model.Email;
                user.UserName = model.Email;
                user.EmailConfirmed = false;
            }

            return await _userManager.UpdateAsync(user);
        }

        public async Task<string?> DeleteAsync(int id)
        {
            var veterinarian = await GetByIdAsync(id);

            if (veterinarian == null)
            {
                return "Veteriner bulunamadı.";
            }

            var hasAppointments = await _context.Appointments
                .AnyAsync(a => a.VeterinarianId == id);

            if (hasAppointments)
            {
                return "Bu veterinere bağlı randevular bulunduğu için veteriner silinemez.";
            }

            var user = veterinarian.ApplicationUser;

            if (await _userManager.IsInRoleAsync(user, "Admin") ||
                await _userManager.IsInRoleAsync(user, "Uye"))
            {
                return "Bu kullanıcı hesabı başka bir role sahip olduğu için silinemez.";
            }

            var hasPets = await _context.Pets
                .AnyAsync(p => p.OwnerId == user.Id);

            if (hasPets)
            {
                return "Bu kullanıcıya bağlı evcil hayvanlar bulunduğu için hesap silinemez.";
            }

            await using var transaction = await _context.Database
                .BeginTransactionAsync();

            try
            {
                _context.Veterinarians.Remove(veterinarian);

                await _context.SaveChangesAsync();

                var result = await _userManager.DeleteAsync(user);

                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();

                    return string.Join(" ",
                        result.Errors.Select(e => e.Description));
                }

                await transaction.CommitAsync();

                return null;
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();

                return "İlişkili kayıtlar veya veritabanı hatası nedeniyle veteriner silinemedi.";
            }
        }
    }
}
