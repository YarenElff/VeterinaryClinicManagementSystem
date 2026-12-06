using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.Services;
using VeterinaryClinicManagementSystem.ViewModels;

namespace VeterinaryClinicManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VeterinariansController : Controller
    {
        private readonly VeterinarianManagementService _veterinarianService;

        public VeterinariansController(
            VeterinarianManagementService veterinarianService)
        {
            _veterinarianService = veterinarianService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var veterinarians = await _veterinarianService.GetAllAsync();

            return View(veterinarians);
        }

        [HttpGet]
        public async Task<IActionResult> Specializations([FromRoute] int id)
        {
            var model = await _veterinarianService.GetSpecializationsAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Specializations(
            [FromRoute] int id, [FromForm] VeterinarianSpecializationsViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            var page = await _veterinarianService.GetSpecializationsAsync(id);

            if (page == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var errorMessage = await _veterinarianService.UpdateSpecializationsAsync(
                    id, model.SelectedSpecializationIds);

                if (errorMessage == null)
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, errorMessage);
            }

            page.SelectedSpecializationIds = model.SelectedSpecializationIds;
            return View(page);
        }

        [HttpGet]
        public async Task<IActionResult> Services([FromRoute] int id)
        {
            var model = await _veterinarianService.GetServicesAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Services(
            [FromRoute] int id, [FromForm] VeterinarianServicesViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            var page = await _veterinarianService.GetServicesAsync(id);

            if (page == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var errorMessage = await _veterinarianService.UpdateServicesAsync(
                    id, model.SelectedServiceIds);

                if (errorMessage == null)
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, errorMessage);
            }

            page.SelectedServiceIds = model.SelectedServiceIds;
            return View(page);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var veterinarian = await _veterinarianService
                .GetByIdAsync(id);

            if (veterinarian == null)
            {
                return NotFound();
            }

            var model = new VeterinarianEditViewModel
            {
                Id = veterinarian.Id,
                FirstName = veterinarian.ApplicationUser.FirstName,
                LastName = veterinarian.ApplicationUser.LastName,
                Email = veterinarian.ApplicationUser.Email!
            };

            return View(model);
        }

        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(
    [FromRoute] int id,
    VeterinarianEditViewModel model)
{
    if (id != model.Id)
    {
        return BadRequest();
    }

    var veterinarian = await _veterinarianService
        .GetByIdAsync(id);

    if (veterinarian == null)
    {
        return NotFound();
    }

    if (!ModelState.IsValid)
    {
        return View(model);
    }

    var result = await _veterinarianService
        .UpdateAsync(model);

    if (result.Succeeded)
    {
        return RedirectToAction(nameof(Index));
    }

    foreach (var error in result.Errors)
    {
        ModelState.AddModelError(
            string.Empty, error.Description);
    }

    return View(model);
}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            VeterinarianCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _veterinarianService.CreateAsync(model);

            if (result.Succeeded)
            {
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var veterinarian = await _veterinarianService
                .GetByIdAsync(id);

            if (veterinarian == null)
            {
                return NotFound();
            }

            return View(veterinarian);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(
            [FromRoute] int id)
        {
            var veterinarian = await _veterinarianService
                .GetByIdAsync(id);

            if (veterinarian == null)
            {
                return NotFound();
            }

            var errorMessage = await _veterinarianService
                .DeleteAsync(id);

            if (errorMessage != null)
            {
                ModelState.AddModelError(
                    string.Empty, errorMessage);

                return View("Delete", veterinarian);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
