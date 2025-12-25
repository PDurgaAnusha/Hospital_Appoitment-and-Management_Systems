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
    [ApiController]
    [ExceptionHandler]
    [Route("api/[controller]")]
    [EnableCors("MycorsPolicy")]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _service;

        public DoctorsController(IDoctorService service)
        {
            _service = service;
        }

        [HttpGet]
        [Authorize(Roles = "Doctor,Patient")]
        public IActionResult GetAllDoctors()
        {
            var doctors = _service.GetAllDoctors();
            return Ok(doctors);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Doctor,Patient")]
        public IActionResult GetDoctor(int id)
        {
            try
            {
                var doctor = _service.GetDoctorById(id);
                return Ok(doctor);
            }
            catch (DoctorNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("by-user/{userId:int}")]
        [Authorize(Roles = "Doctor,Patient")]
        public IActionResult GetDoctorByUserId(int userId)
        {
            try
            {
                var doctor = _service.GetDoctorByUserId(userId);
                return Ok(doctor);
            }
            catch (DoctorNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("current")]
        [Authorize(Roles = "Doctor")]
        public IActionResult GetCurrentDoctor()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return BadRequest("Invalid user ID in token");
                }

                var doctor = _service.GetDoctorByUserId(userId);
                return Ok(doctor);
            }
            catch (DoctorNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Doctor")]
        public IActionResult CreateDoctor(Doctor doctor)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return BadRequest("Invalid user ID in token");
                }

                doctor.UserId = userId;
                _service.CreateDoctor(doctor);
                return StatusCode(201, "Doctor created successfully.");
            }
            catch (DoctorAlreadyExistsException ex)
            {
                return Conflict(ex.Message);
            }
            catch (DoctorCreationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Doctor")]
        public IActionResult UpdateDoctor(int id, Doctor doctor)
        {
            if (id != doctor.DoctorId)
                return BadRequest("Doctor ID mismatch.");

            if (!ModelState.IsValid)
                return BadRequest("Invalid doctor data.");

            try
            {
                _service.UpdateDoctor(doctor);
                return Ok("Doctor updated successfully.");
            }
            catch (DoctorNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (DoctorUpdateException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Doctor")]
        public IActionResult DeleteDoctor(int id)
        {
            try
            {
                _service.DeleteDoctor(id);
                return Ok("Doctor deleted successfully.");
            }
            catch (DoctorNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (DoctorDeletionException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("search/location-specialty")]
        [Authorize(Roles = "Doctor,Patient")]
        public IActionResult SearchByLocationAndSpecialty(string locationName, string specialty)
        {
            try
            {
                var result = _service.SearchDoctorsByLocationAndSpecialty(locationName, specialty);
                return Ok(result);
            }
            catch (DoctorSearchException ex)
            {
                return NotFound(ex.Message);
            }
            catch
            {
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpDelete("delete-by-name/{name}")]
        [Authorize(Roles = "Doctor")]
        public IActionResult DeleteDoctorByName(string name)
        {
            try
            {
                _service.DeleteDoctorByName(name);
                return Ok($"Doctor '{name}' deleted successfully.");
            }
            catch (DoctorNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (DoctorDeletionException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("update-by-name/{name}")]
        [Authorize(Roles = "Doctor")]
        public IActionResult UpdateDoctorByName(string name, Doctor doctor)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid doctor data.");

            try
            {
                _service.UpdateDoctorByName(name, doctor);
                return Ok($"Doctor '{name}' updated successfully.");
            }
            catch (DoctorNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (DoctorUpdateException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id}/upload-image")]
        [Authorize(Roles = "Doctor")]
        public IActionResult UploadProfileImage(int id, IFormFile image)
        {
            var result = _service.UploadProfileImage(id, image);

            if (result == "Image uploaded successfully")
                return Ok(new { message = result });

            return BadRequest(new { message = result });
        }
    }
}