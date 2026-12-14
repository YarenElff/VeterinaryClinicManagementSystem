using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.Models;
using VeterinaryClinicManagementSystem.Services;
using VeterinaryClinicManagementSystem.ViewModels;

namespace VeterinaryClinicManagementSystem.Controllers
{
    [Authorize(Roles = "Admin,Veteriner")]
    public class AppointmentManagementController : Controller
    {
        private readonly AppointmentService _appointmentService;

        public AppointmentManagementController(AppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var appointments = await _appointmentService.GetForManagementAsync(
                CurrentUserId, User.IsInRole("Admin"));
            return View(appointments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Approve([FromRoute] int id) =>
            DecideAsync(id, AppointmentStatus.Approved);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Reject([FromRoute] int id) =>
            DecideAsync(id, AppointmentStatus.Rejected);

        [Authorize(Roles = "Veteriner")]
        [HttpGet]
        public async Task<IActionResult> ExaminationNote([FromRoute] int id)
        {
            var (found, invalidState, model) = await _appointmentService
                .GetExaminationNoteAsync(id, CurrentUserId);
            if (!found)
            {
                return NotFound();
            }

            if (invalidState)
            {
                return Conflict("Muayene notu yalnızca tamamlanmış randevulara eklenebilir.");
            }

            return View(model);
        }

        [Authorize(Roles = "Veteriner")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExaminationNote(
            [FromRoute] int id, [FromForm] ExaminationNoteViewModel model)
        {
            var (found, invalidState, currentModel) = await _appointmentService
                .GetExaminationNoteAsync(id, CurrentUserId);
            if (!found)
            {
                return NotFound();
            }

            if (invalidState)
            {
                return Conflict("Muayene notu yalnızca tamamlanmış randevulara eklenebilir.");
            }

            if (!ModelState.IsValid)
            {
                return View(currentModel);
            }

            var (saved, stateChanged) = await _appointmentService.SaveExaminationNoteAsync(
                id, CurrentUserId, model.ExaminationNote);
            if (!saved)
            {
                return NotFound();
            }

            if (stateChanged)
            {
                return Conflict("Muayene notu yalnızca tamamlanmış randevulara eklenebilir.");
            }

            TempData["SuccessMessage"] = "Muayene notu kaydedildi.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> DecideAsync(int id, AppointmentStatus decision)
        {
            var (found, forbidden, invalidState) = await _appointmentService.DecideAsync(
                id, CurrentUserId, User.IsInRole("Admin"), decision);

            if (!found)
            {
                return NotFound();
            }

            if (forbidden)
            {
                return Forbid();
            }

            if (invalidState)
            {
                return Conflict("Yalnızca bekleyen randevular onaylanabilir veya reddedilebilir.");
            }

            TempData["SuccessMessage"] = decision == AppointmentStatus.Approved
                ? "Randevu onaylandı."
                : "Randevu reddedildi.";
            return RedirectToAction(nameof(Index));
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }
}
