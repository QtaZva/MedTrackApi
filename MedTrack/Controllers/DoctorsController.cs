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
    public class DoctorsController : ControllerBase
    {
        private readonly DoctorService _doctorService;

        public DoctorsController(DoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDoctorById(string id)
        {
            try
            {
                var doctor = await _doctorService.GetByIdAsync(id);
                if (doctor == null)
                    return NotFound("Доктор не найден");
                return Ok(doctor);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<Doctor>>> Get()
        {
            var doctors = await _doctorService.GetAsync();
            return Ok(doctors);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Doctor doctor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _doctorService.CreateAsync(doctor);
            return CreatedAtAction(nameof(Get), new { id = doctor.Id }, doctor);
        }

        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, Doctor doctor)
        {
            if (!ObjectId.TryParse(id, out _) || id != doctor.Id)
                return BadRequest("Некорректный или несоответствующий ID");

            var existingDoctor = await _doctorService.GetAsync(id);
            if (existingDoctor == null)
                return NotFound();

            await _doctorService.UpdateAsync(id, doctor);
            return NoContent();
        }

        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return BadRequest("Некорректный формат ID");

            var doctor = await _doctorService.GetAsync(id);
            if (doctor == null)
                return NotFound();

            await _doctorService.RemoveAsync(id);
            return NoContent();
        }
    }
}
