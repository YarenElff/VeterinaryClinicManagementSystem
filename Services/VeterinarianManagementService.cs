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
    }
}