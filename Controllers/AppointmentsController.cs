using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.Services;
using VeterinaryClinicManagementSystem.ViewModels;

namespace VeterinaryClinicManagementSystem.Controllers
{
    [Authorize(Roles = "Uye")]
    public class AppointmentsController : Controller
    {
        private readonly AppointmentService _appointmentService;

        public AppointmentsController(AppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var appointments = await _appointmentService.GetForOwnerAsync(CurrentUserId);
            return View(appointments);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View(await _appointmentService.GetCreateViewModelAsync(CurrentUserId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] AppointmentCreateViewModel model)
        {
            if (model.PetId.HasValue &&
                !await _appointmentService.OwnsPetAsync(model.PetId.Value, CurrentUserId))
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await PopulateOptionsAsync(model);
                return View(model);
            }

            var (petFound, error) = await _appointmentService.CreateAsync(CurrentUserId, model);
            if (!petFound)
            {
                return NotFound();
            }

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                await PopulateOptionsAsync(model);
                return View(model);
            }

            TempData["SuccessMessage"] = "Randevu talebiniz oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private async Task PopulateOptionsAsync(AppointmentCreateViewModel model)
        {
            var options = await _appointmentService.GetCreateViewModelAsync(CurrentUserId);
            model.Pets = options.Pets;
            model.Services = options.Services;
            model.Veterinarians = options.Veterinarians;
        }
    }
}
