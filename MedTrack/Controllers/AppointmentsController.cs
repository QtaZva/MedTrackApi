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
    public class AppointmentsController : ControllerBase
    {
        private readonly AppointmentService _appointmentService;

        public AppointmentsController(AppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        public async Task<ActionResult<List<Appointment>>> Get()
        {
            var appointments = await _appointmentService.GetAsync();
            return Ok(appointments);
        }

        [HttpGet("{id:length(24)}")]
        public async Task<ActionResult<Appointment>> Get(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return BadRequest("Некорректный формат ID");

            var appointment = await _appointmentService.GetAsync(id);
            return appointment == null ? NotFound() : Ok(appointment);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _appointmentService.CreateAsync(appointment);
            return CreatedAtAction(nameof(Get), new { id = appointment.Id }, appointment);
        }

        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, Appointment appointment)
        {
            if (!ObjectId.TryParse(id, out _) || id != appointment.Id)
                return BadRequest("Некорректный или несоответствующий ID");

            var existingAppointment = await _appointmentService.GetAsync(id);
            if (existingAppointment == null)
                return NotFound();

            await _appointmentService.UpdateAsync(id, appointment);
            return NoContent();
        }

        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (!ObjectId.TryParse(id, out _))
                return BadRequest("Некорректный формат ID");

            var appointment = await _appointmentService.GetAsync(id);
            if (appointment == null)
                return NotFound();

            await _appointmentService.RemoveAsync(id);
            return NoContent();
        }
    }
}
