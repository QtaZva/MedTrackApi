using MedTrack.Models;
using MedTrack.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedTrack.Controllers
{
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
            var patient = await _patientService.GetAsync(id);

            if (patient == null)
            {
                return NotFound();
            }

            return Ok(patient);
        }
    }
}
