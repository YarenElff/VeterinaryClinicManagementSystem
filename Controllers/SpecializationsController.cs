using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.Services;
using VeterinaryClinicManagementSystem.Models;
using VeterinaryClinicManagementSystem.ViewModels;

namespace VeterinaryClinicManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class SpecializationsController : Controller
    {
        private readonly SpecializationService _specializationService;

        public SpecializationsController(
            SpecializationService specializationService)
        {
            _specializationService = specializationService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var specializations = await _specializationService
                .GetAllAsync();

            return View(specializations);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            SpecializationCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var specialization = new Specialization
            {
                Name = model.Name.Trim()
            };

            await _specializationService
                .CreateAsync(specialization);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var specialization = await _specializationService
                .GetByIdAsync(id);

            if (specialization == null)
            {
                return NotFound();
            }

            var model = new SpecializationEditViewModel
            {
                Id = specialization.Id,
                Name = specialization.Name
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromRoute] int id,
            SpecializationEditViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var specialization = new Specialization
            {
                Id = model.Id,
                Name = model.Name.Trim()
            };

            var result = await _specializationService
                .UpdateAsync(specialization);

            if (!result)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var specialization = await _specializationService.GetByIdAsync(id);

            if (specialization == null)
            {
                return NotFound();
            }

            return View(specialization);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
        {
            var specialization = await _specializationService.GetByIdAsync(id);

            if (specialization == null)
            {
                return NotFound();
            }

            var errorMessage = await _specializationService.DeleteAsync(id);

            if (errorMessage != null)
            {
                ModelState.AddModelError(string.Empty, errorMessage);

                return View("Delete", specialization);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}