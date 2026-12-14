using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicManagementSystem.DTOs;
using VeterinaryClinicManagementSystem.Services;
using VeterinaryClinicManagementSystem.ViewModels;

namespace VeterinaryClinicManagementSystem.Controllers
{
    [ApiController]
    [Route("api/pets/{petId:int}/vaccinations")]
    [Authorize(Roles = "Uye")]
    public class VaccinationsApiController : ControllerBase
    {
        private readonly VaccinationService _vaccinationService;

        public VaccinationsApiController(VaccinationService vaccinationService)
        {
            _vaccinationService = vaccinationService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VaccinationDto>>> GetForPet(
            [FromRoute] int petId)
        {
            var page = await _vaccinationService.GetForPetAsync(petId, CurrentUserId);
            if (page == null)
            {
                return NotFound();
            }

            return Ok(page.Vaccinations.Select(vaccination => ToDto(petId, vaccination)));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<VaccinationDto>> GetById(
            [FromRoute] int petId, [FromRoute] int id)
        {
            var vaccination = await _vaccinationService.GetByOwnerAsync(
                petId, id, CurrentUserId);
            if (vaccination == null)
            {
                return NotFound();
            }

            return Ok(new VaccinationDto
            {
                Id = vaccination.Id,
                PetId = vaccination.PetId,
                VaccineName = vaccination.VaccineName,
                VaccinationDate = vaccination.VaccinationDate,
                NextDoseDate = vaccination.NextDoseDate
            });
        }

        [HttpPost]
        public async Task<ActionResult<VaccinationDto>> Create(
            [FromRoute] int petId, [FromBody] VaccinationWriteDto dto)
        {
            var form = ToFormViewModel(dto);
            var id = await _vaccinationService.CreateAndGetIdAsync(
                petId, CurrentUserId, form);
            if (id == null)
            {
                return NotFound();
            }

            var created = new VaccinationDto
            {
                Id = id.Value,
                PetId = petId,
                VaccineName = form.VaccineName.Trim(),
                VaccinationDate = form.VaccinationDate!.Value,
                NextDoseDate = form.NextDoseDate!.Value
            };

            return CreatedAtAction(
                nameof(GetById), new { petId, id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            [FromRoute] int petId,
            [FromRoute] int id,
            [FromBody] VaccinationWriteDto dto)
        {
            var updated = await _vaccinationService.UpdateAsync(
                petId, id, CurrentUserId, ToFormViewModel(dto));
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int petId, [FromRoute] int id)
        {
            var deleted = await _vaccinationService.DeleteAsync(
                petId, id, CurrentUserId);
            return deleted ? NoContent() : NotFound();
        }

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        private static VaccinationFormViewModel ToFormViewModel(VaccinationWriteDto dto)
        {
            return new VaccinationFormViewModel
            {
                VaccineName = dto.VaccineName,
                VaccinationDate = dto.VaccinationDate,
                NextDoseDate = dto.NextDoseDate
            };
        }

        private static VaccinationDto ToDto(
            int petId, VaccinationListItemViewModel vaccination)
        {
            return new VaccinationDto
            {
                Id = vaccination.Id,
                PetId = petId,
                VaccineName = vaccination.VaccineName,
                VaccinationDate = vaccination.VaccinationDate,
                NextDoseDate = vaccination.NextDoseDate
            };
        }
    }
}
