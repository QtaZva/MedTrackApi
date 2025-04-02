using MedTrack.Models;
using MedTrack.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace MedTrack.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly PatientService _patientService;

        public PatientsController(PatientService patientService)
        {
            _patientService = patientService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Patient>>> Get()
        {
            var patients = await _patientService.GetAsync();
            return Ok(patients);
        }

        [HttpGet("{id:length(24)}")]
        public async Task<ActionResult<Patient>> Get(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return BadRequest("Некорректный формат ID");

            var patient = await _patientService.GetAsync(id);
            return patient == null ? NotFound() : Ok(patient);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Patient patient)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _patientService.CreateAsync(patient);
            return CreatedAtAction(nameof(Get), new { id = patient.Id }, patient);
        }

        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, Patient patient)
        {
            if (!ObjectId.TryParse(id, out _) || id != patient.Id)
                return BadRequest("Некорректный или несоответствующий ID");

            var existingPatient = await _patientService.GetAsync(id);
            if (existingPatient == null)
                return NotFound();

            await _patientService.UpdateAsync(id, patient);
            return NoContent();
        }

        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return BadRequest("Некорректный формат ID");

            var patient = await _patientService.GetAsync(id);
            if (patient == null)
                return NotFound();

            await _patientService.RemoveAsync(id);
            return NoContent();
        }
    }
}
