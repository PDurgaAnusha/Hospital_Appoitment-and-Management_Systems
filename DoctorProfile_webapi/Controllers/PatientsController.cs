using HospitalAppointment.Aspects;
using HospitalAppointment.Exceptions;
using HospitalAppointment.Models;
using HospitalAppointment.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HospitalAppointment.Controllers
{
    [Route("api/[controller]")]
    [ExceptionHandler]
    [ApiController]
    [EnableCors("MycorsPolicy")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _service;

        public PatientsController(IPatientService service)
        {
            _service = service;
        }

        [HttpGet]
        // [Authorize(Roles = "Doctor,Patient")]  // Temporarily disabled for testing
        public IActionResult GetAllPatients()
        {
            var patients = _service.GetAllPatients();
            return Ok(patients);
        }

        [HttpGet("{id:int}", Name = "GetPatient")]
        [Authorize(Roles = "Doctor,Patient")]
        public IActionResult GetPatientById(int id)
        {
            try
            {
                var patient = _service.GetPatientById(id);
                return Ok(patient);
            }
            catch (ProfileNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("by-user/{userId:int}")]
        [Authorize(Roles = "Doctor,Patient")]
        public IActionResult GetPatientByUserId(int userId)
        {
            try
            {
                var patient = _service.GetPatientByUserId(userId);
                return Ok(patient);
            }
            catch (ProfileNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("current")]
        [Authorize(Roles = "Patient")]
        public IActionResult GetCurrentPatient()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return BadRequest("Invalid user ID in token");
                }

                var patient = _service.GetPatientByUserId(userId);
                return Ok(patient);
            }
            catch (ProfileNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Patient")]
        public IActionResult AddPatient([FromBody] Patient patient)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return BadRequest("Invalid user ID in token");
            }

            patient.UserId = userId;
            var resultId = _service.AddPatient(patient);
            return CreatedAtAction(nameof(GetPatientById), new { id = patient.PatientId }, patient);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Patient")]
        public IActionResult UpdatePatient(int id, [FromBody] Patient patient)
        {
            if (id != patient.PatientId)
            {
                return BadRequest("Patient ID in the route does not match PatientId in the body.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var result = _service.UpdatePatient(id, patient);
                return Ok(new { Message = $"Patient with ID {id} updated successfully" });
            }
            catch (ProfileNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Patient")]
        public IActionResult DeletePatient(int id)
        {
            try
            {
                _service.DeletePatientById(id);
                return NoContent();
            }
            catch (ProfileNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}