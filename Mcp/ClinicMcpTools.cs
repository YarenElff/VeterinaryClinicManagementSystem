using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using ModelContextProtocol.Server;
using VeterinaryClinicManagementSystem.Services;
using VeterinaryClinicManagementSystem.ViewModels;

namespace VeterinaryClinicManagementSystem.Mcp;

[McpServerToolType]
public sealed class ClinicMcpTools
{
    private readonly AppointmentService _appointmentService;
    private readonly VaccinationService _vaccinationService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ClinicMcpTools(
        AppointmentService appointmentService,
        VaccinationService vaccinationService,
        IHttpContextAccessor httpContextAccessor)
    {
        _appointmentService = appointmentService;
        _vaccinationService = vaccinationService;
        _httpContextAccessor = httpContextAccessor;
    }

    [McpServerTool, Authorize(Roles = "Uye")]
    [Description("Belirtilen gün ve hizmet için, gerekiyorsa seçilen veterinerin uygun randevu başlangıç saatlerini listeler. Saatler 30 dakikalık adımlarla sunulur.")]
    public async Task<object> GetAvailableAppointmentTimes(
        [Description("Hizmet kaydı numarası.")] int serviceId,
        [Description("Gün; YYYY-MM-DD biçiminde.")] string date,
        [Description("İsteğe bağlı veteriner kaydı numarası.")] int? veterinarianId = null)
    {
        if (serviceId <= 0 || (veterinarianId.HasValue && veterinarianId.Value <= 0) ||
            !DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var appointmentDate))
        {
            return new { success = false, message = "Hizmet/veteriner numarası veya tarih biçimi geçersiz." };
        }

        var slots = await _appointmentService.GetAvailableSlotsAsync(
            appointmentDate, serviceId, veterinarianId);
        return new { success = true, slots };
    }

    [McpServerTool, Authorize(Roles = "Uye")]
    [Description("Giriş yapan üyenin sahibi olduğu hayvanın aşı geçmişini ve sonraki doz tarihlerini gösterir.")]
    public async Task<object> GetMyPetVaccinationSchedule(
        [Description("Üyenin kendi hayvan kaydı numarası.")] int petId)
    {
        if (petId <= 0)
        {
            return new { success = false, message = "Hayvan numarası pozitif olmalıdır." };
        }

        var ownerId = CurrentUserId;
        if (ownerId == null)
        {
            return new { success = false, message = "Kimliği doğrulanmış üye bulunamadı." };
        }

        var schedule = await _vaccinationService.GetForPetAsync(petId, ownerId);
        return schedule == null
            ? new { success = false, message = "Hayvan bulunamadı veya bu hayvan size ait değil." }
            : new { success = true, schedule };
    }

    [McpServerTool, Authorize(Roles = "Uye")]
    [Description("Giriş yapan üyenin kendi hayvanı için, mevcut randevu kurallarını denetleyerek Bekliyor durumunda randevu talebi oluşturur.")]
    public async Task<object> CreateAppointmentForMyPet(
        [Description("Üyenin kendi hayvan kaydı numarası.")] int petId,
        [Description("Hizmet kaydı numarası.")] int serviceId,
        [Description("Veteriner kaydı numarası.")] int veterinarianId,
        [Description("Yerel tarih ve saat; ISO 8601 biçiminde, ör. 2026-12-20T10:30:00.")] string appointmentDate)
    {
        var ownerId = CurrentUserId;
        if (ownerId == null)
        {
            return new { success = false, message = "Kimliği doğrulanmış üye bulunamadı." };
        }

        if (!DateTime.TryParseExact(appointmentDate, "yyyy-MM-dd'T'HH:mm:ss",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
        {
            return new { success = false, message = "Tarih/saat biçimi YYYY-MM-DDTHH:mm:ss olmalıdır." };
        }

        var model = new AppointmentCreateViewModel
        {
            PetId = petId,
            ServiceId = serviceId,
            VeterinarianId = veterinarianId,
            AppointmentDate = start
        };
        var validationResults = new List<ValidationResult>();
        if (!Validator.TryValidateObject(model, new ValidationContext(model), validationResults,
                validateAllProperties: true))
        {
            return new { success = false, message = string.Join(" ", validationResults.Select(item => item.ErrorMessage)) };
        }

        var (petFound, error) = await _appointmentService.CreateAsync(ownerId, model);
        if (!petFound)
        {
            return new { success = false, message = "Hayvan bulunamadı veya bu hayvan size ait değil." };
        }
        return error == null
            ? new { success = true, message = "Randevu talebi Bekliyor durumunda oluşturuldu." }
            : new { success = false, message = error };
    }

    private string? CurrentUserId =>
        _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
}
