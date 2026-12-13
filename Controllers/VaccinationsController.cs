using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.Services;
using VeterinaryClinicManagementSystem.ViewModels;

namespace VeterinaryClinicManagementSystem.Controllers
{
    [Authorize(Roles = "Uye")]
    public class VaccinationsController : Controller
    {
        private readonly VaccinationService _vaccinationService;
        private readonly PetService _petService;

        public VaccinationsController(
            VaccinationService vaccinationService,
            PetService petService)
        {
            _vaccinationService = vaccinationService;
            _petService = petService;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] int petId)
        {
            var page = await _vaccinationService.GetForPetAsync(petId, CurrentUserId);
            return page == null ? NotFound() : View(page);
        }

        [HttpGet]
        public async Task<IActionResult> Create([FromQuery] int petId)
        {
            var pet = await _petService.GetByOwnerAsync(petId, CurrentUserId);
            if (pet == null)
            {
                return NotFound();
            }

            ViewBag.PetName = pet.Name;
            return View(new VaccinationFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [FromQuery] int petId, VaccinationFormViewModel model)
        {
            var pet = await _petService.GetByOwnerAsync(petId, CurrentUserId);
            if (pet == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.PetName = pet.Name;
                return View(model);
            }

            if (!await _vaccinationService.CreateAsync(petId, CurrentUserId, model))
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Aşı kaydı eklendi.";
            return RedirectToAction(nameof(Index), new { petId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromQuery] int petId, [FromRoute] int id)
        {
            var vaccination = await _vaccinationService.GetByOwnerAsync(
                petId, id, CurrentUserId);
            if (vaccination == null)
            {
                return NotFound();
            }

            ViewBag.PetName = vaccination.Pet.Name;
            return View(ToFormViewModel(vaccination));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromQuery] int petId, [FromRoute] int id, VaccinationFormViewModel model)
        {
            var vaccination = await _vaccinationService.GetByOwnerAsync(
                petId, id, CurrentUserId);
            if (vaccination == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.PetName = vaccination.Pet.Name;
                return View(model);
            }

            if (!await _vaccinationService.UpdateAsync(
                    petId, id, CurrentUserId, model))
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Aşı kaydı güncellendi.";
            return RedirectToAction(nameof(Index), new { petId });
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromQuery] int petId, [FromRoute] int id)
        {
            var vaccination = await _vaccinationService.GetByOwnerAsync(
                petId, id, CurrentUserId);
            if (vaccination == null)
            {
                return NotFound();
            }

            return View(ToFormViewModel(vaccination));
        }

        [HttpPost, ActionName(nameof(Delete))]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            [FromQuery] int petId, [FromRoute] int id)
        {
            if (!await _vaccinationService.DeleteAsync(petId, id, CurrentUserId))
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Aşı kaydı silindi.";
            return RedirectToAction(nameof(Index), new { petId });
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private static VaccinationFormViewModel ToFormViewModel(Models.Vaccination vaccination)
        {
            return new VaccinationFormViewModel
            {
                VaccineName = vaccination.VaccineName,
                VaccinationDate = vaccination.VaccinationDate,
                NextDoseDate = vaccination.NextDoseDate
            };
        }
    }
}
