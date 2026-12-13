using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.Services;
using VeterinaryClinicManagementSystem.ViewModels;

namespace VeterinaryClinicManagementSystem.Controllers
{
    [Authorize(Roles = "Uye")]
    public class PetsController : Controller
    {
        private readonly PetService _petService;

        public PetsController(PetService petService)
        {
            _petService = petService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var pets = await _petService.GetForOwnerAsync(CurrentUserId);
            return View(pets);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new PetFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PetFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _petService.CreateAsync(model, CurrentUserId);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id)
        {
            var pet = await _petService.GetByOwnerAsync(id, CurrentUserId);
            if (pet == null)
            {
                return NotFound();
            }

            return View(ToFormViewModel(pet));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, PetFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!await _petService.UpdateAsync(id, CurrentUserId, model))
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var pet = await _petService.GetByOwnerAsync(id, CurrentUserId);
            if (pet == null)
            {
                return NotFound();
            }

            return View(ToFormViewModel(pet));
        }

        [HttpPost, ActionName(nameof(Delete))]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
        {
            var result = await _petService.DeleteAsync(id, CurrentUserId);
            if (!result.Found)
            {
                return NotFound();
            }

            if (!result.Deleted)
            {
                var pet = await _petService.GetByOwnerAsync(id, CurrentUserId);
                if (pet == null)
                {
                    return NotFound();
                }

                ModelState.AddModelError(string.Empty,
                    "Aşı veya randevu kaydı bulunan hayvan silinemez.");
                Response.StatusCode = StatusCodes.Status409Conflict;
                return View("Delete", ToFormViewModel(pet));
            }

            return RedirectToAction(nameof(Index));
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private static PetFormViewModel ToFormViewModel(Models.Pet pet)
        {
            return new PetFormViewModel
            {
                Name = pet.Name,
                Species = pet.Species,
                Breed = pet.Breed,
                BirthDate = pet.BirthDate,
                Weight = pet.Weight
            };
        }
    }
}
