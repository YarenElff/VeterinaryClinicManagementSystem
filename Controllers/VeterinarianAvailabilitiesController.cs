using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.Services;
using VeterinaryClinicManagementSystem.ViewModels;

namespace VeterinaryClinicManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VeterinarianAvailabilitiesController : Controller
    {
        private readonly VeterinarianAvailabilityService _availabilityService;

        public VeterinarianAvailabilitiesController(
            VeterinarianAvailabilityService availabilityService)
        {
            _availabilityService = availabilityService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _availabilityService.GetAllAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new VeterinarianAvailabilityCreateViewModel
            {
                Veterinarians = await _availabilityService.GetVeterinarianOptionsAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [FromForm] VeterinarianAvailabilityCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Veterinarians = await _availabilityService.GetVeterinarianOptionsAsync();
                return View(model);
            }

            var (_, error) = await _availabilityService.SaveAsync(null, model);
            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                model.Veterinarians = await _availabilityService.GetVeterinarianOptionsAsync();
                return View(model);
            }

            TempData["SuccessMessage"] = "Veteriner müsaitlik saati eklendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id)
        {
            var availability = await _availabilityService.GetByIdAsync(id);
            if (availability == null)
            {
                return NotFound();
            }

            var model = new VeterinarianAvailabilityEditViewModel
            {
                VeterinarianId = availability.VeterinarianId,
                Day = availability.Day,
                StartTime = availability.StartTime,
                EndTime = availability.EndTime,
                Veterinarians = await _availabilityService.GetVeterinarianOptionsAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromRoute] int id,
            [FromForm] VeterinarianAvailabilityEditViewModel model)
        {
            if (await _availabilityService.GetByIdAsync(id) == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                model.Veterinarians = await _availabilityService.GetVeterinarianOptionsAsync();
                return View(model);
            }

            var (found, error) = await _availabilityService.SaveAsync(id, model);
            if (!found)
            {
                return NotFound();
            }

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                model.Veterinarians = await _availabilityService.GetVeterinarianOptionsAsync();
                return View(model);
            }

            TempData["SuccessMessage"] = "Veteriner müsaitlik saati güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var availability = await _availabilityService.GetByIdAsync(id);
            if (availability == null)
            {
                return NotFound();
            }

            return View(new VeterinarianAvailabilityListItemViewModel
            {
                Id = availability.Id,
                VeterinarianId = availability.VeterinarianId,
                VeterinarianName = $"{availability.Veterinarian.ApplicationUser.FirstName} {availability.Veterinarian.ApplicationUser.LastName}",
                Day = availability.Day,
                StartTime = availability.StartTime,
                EndTime = availability.EndTime
            });
        }

        [HttpPost, ActionName(nameof(Delete))]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
        {
            if (!await _availabilityService.DeleteAsync(id))
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Veteriner müsaitlik saati silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}
