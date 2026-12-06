using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Models;

namespace VeterinaryClinicManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Service> Services { get; set; }
        public DbSet<Veterinarian> Veterinarians { get; set; }
        public DbSet<Specialization> Specializations { get; set; }
        public DbSet<VeterinarianSpecialization> VeterinarianSpecializations { get; set; }
        public DbSet<VeterinarianService> VeterinarianServices { get; set; }
        public DbSet<ClinicWorkingHour> ClinicWorkingHours { get; set; }
        public DbSet<VeterinarianAvailability> VeterinarianAvailabilities { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<Vaccination> Vaccinations { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Service)
            .WithMany()
            .HasForeignKey(a => a.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<VeterinarianService>()
            .HasOne(vs => vs.Service)
            .WithMany()
            .HasForeignKey(vs => vs.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Veterinarian)
            .WithMany()
            .HasForeignKey(a => a.VeterinarianId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<VeterinarianSpecialization>()
            .HasOne(vs => vs.Specialization)
            .WithMany()
            .HasForeignKey(vs => vs.SpecializationId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<VeterinarianSpecialization>()
                .HasKey(vs => new
                {
                    vs.VeterinarianId,
                    vs.SpecializationId
                });

            modelBuilder.Entity<VeterinarianService>()
                .HasKey(vs => new
                {
                    vs.VeterinarianId,
                    vs.ServiceId
                });

            modelBuilder.Entity<Veterinarian>()
                .HasOne(v => v.ApplicationUser)
                .WithOne()
                .HasForeignKey<Veterinarian>(v => v.ApplicationUserId);
        }
    }
}