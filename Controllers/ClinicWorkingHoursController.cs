using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.Services;
using VeterinaryClinicManagementSystem.ViewModels;

namespace VeterinaryClinicManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ClinicWorkingHoursController : Controller
    {
        private readonly ClinicWorkingHoursService _workingHoursService;

        public ClinicWorkingHoursController(ClinicWorkingHoursService workingHoursService)
        {
            _workingHoursService = workingHoursService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _workingHoursService.GetAllAsync());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new ClinicWorkingHourCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] ClinicWorkingHourCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var (_, error) = await _workingHoursService.SaveAsync(
                null, model.Day!.Value, model.OpeningTime!.Value, model.ClosingTime!.Value);

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id)
        {
            var workingHour = await _workingHoursService.GetByIdAsync(id);

            if (workingHour == null)
            {
                return NotFound();
            }

            return View(new ClinicWorkingHourEditViewModel
            {
                Id = workingHour.Id,
                Day = workingHour.Day,
                OpeningTime = workingHour.OpeningTime,
                ClosingTime = workingHour.ClosingTime
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromRoute] int id, [FromForm] ClinicWorkingHourEditViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                if (await _workingHoursService.GetByIdAsync(id) == null)
                {
                    return NotFound();
                }

                return View(model);
            }

            var (found, error) = await _workingHoursService.SaveAsync(
                id, model.Day!.Value, model.OpeningTime!.Value, model.ClosingTime!.Value);

            if (!found)
            {
                return NotFound();
            }

            if (error != null)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var workingHour = await _workingHoursService.GetByIdAsync(id);

            if (workingHour == null)
            {
                return NotFound();
            }

            return View(workingHour);
        }

        [HttpPost, ActionName(nameof(Delete))]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
        {
            if (!await _workingHoursService.DeleteAsync(id))
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
