using HospitalAppointment.Exceptions;
using HospitalAppointment.Exceptions.HospitalAppointment.Exceptions;
using HospitalAppointment.Models;
using HospitalAppointment.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System;

namespace HospitalAppointment.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [EnableCors("MycorsPolicy")]
    public class AvailabilityController : ControllerBase
    {
        private readonly IAvailabilityService _service;

        public AvailabilityController(IAvailabilityService service)
        {
            _service = service;
        }

        [HttpGet("with-names")]
        //[Authorize(Roles = "Doctor,Patient")]
        public IActionResult GetAvailabilityWithNames()
        {
            try
            {
                var enriched = _service.GetAvailabilityWithNames();
                return Ok(enriched);
            }
            catch (AvailabilityNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        //[Authorize(Roles = "Doctor")]
        public IActionResult Add([FromBody] Availability availability)
        {
            try
            {
                _service.Add(availability);
                return CreatedAtAction(nameof(GetById), new { id = availability.AvailabilityId }, "Availability added successfully");
            }
            catch (AvailabilityNullException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidAvailabilityTimeException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DoctorNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (LocationNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (DoctorAndLocationNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidDoctorLocationLinkException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (AvailabilityConflictException ex)
            {
                return Conflict(ex.Message);
            }
            catch (DoctorDoubleBookedAcrossLocationsException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpGet]
        [Authorize(Roles = "Doctor,Patient")]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        [Authorize(Roles = "Doctor,Patient")]
        public IActionResult GetById(int id)
        {
            try
            {
                return Ok(_service.GetById(id));
            }
            catch (AvailabilityNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPut("{id}")]
        //[Authorize(Roles = "Doctor")]
        public IActionResult Update(int id, [FromBody] Availability availability)
        {
            try
            {
                availability.AvailabilityId = id;
                _service.Update(availability);
                return Ok("Availability updated successfully.");
            }
            catch (AvailabilityNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (DoctorNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (LocationNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidAvailabilityTimeException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidDoctorLocationLinkException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        //[Authorize(Roles = "Doctor")]
        public IActionResult Delete(int id)
        {
            try
            {
                _service.Delete(id);
                return Ok("Availability deleted successfully.");
            }
            catch (AvailabilityNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("search/doctor_id")]
        //[Authorize(Roles = "Doctor,Patient")]
        public IActionResult SearchByDoctorId([FromQuery] int doctorId)
        {
            try
            {
                return Ok(_service.SearchByDoctorId(doctorId));
            }
            catch (DoctorAvailabilityNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("search/location_id")]
        //[Authorize(Roles = "Doctor,Patient")]
        public IActionResult SearchByLocationId([FromQuery] int locationId)
        {
            try
            {
                return Ok(_service.SearchByLocationId(locationId));
            }
            catch (LocationNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("search/locationid-doctorid")]
        //[Authorize(Roles = "Doctor,Patient")]
        public IActionResult SearchByLocationAndDoctorId([FromQuery] int locationId, [FromQuery] int doctorId)
        {
            try
            {
                var results = _service.SearchByLocationAndDoctorId(locationId, doctorId);
                return Ok(results);
            }
            catch (DoctorLocationAvailabilityNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("search/date-doctorid")]
        //[Authorize(Roles = "Doctor,Patient")]
        public IActionResult SearchByDateAndDoctorId([FromQuery] DateTime date, [FromQuery] int doctorId)
        {
            try
            {
                var results = _service.SearchByDateAndDoctorId(date, doctorId);
                return Ok(results);
            }
            catch (DateDoctorAvailabilityNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("search/date-doctorid-locationid")]
        //[Authorize(Roles = "Doctor,Patient")]
        public IActionResult SearchByDateDoctorLocation([FromQuery] DateTime date, [FromQuery] int doctorId, [FromQuery] int locationId)
        {
            try
            {
                var results = _service.SearchByDateDoctorLocation(date, doctorId, locationId);
                return Ok(results);
            }
            catch (DateDoctorLocationAvailabilityNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}


//using HospitalAppointment.Exceptions;
//using HospitalAppointment.Exceptions.HospitalAppointment.Exceptions;
//using HospitalAppointment.Models;
//using HospitalAppointment.Services;
//using Microsoft.AspNetCore.Cors;
//using Microsoft.AspNetCore.Mvc;
//using System;

//namespace HospitalAppointment.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    [EnableCors("MycorsPolicy")]
//    public class AvailabilityController : ControllerBase
//    {
//        private readonly IAvailabilityService _service;

//        public AvailabilityController(IAvailabilityService service)
//        {
//            _service = service;
//        }

//        // ✅ New endpoint to return enriched availability with doctor and location names
//        [HttpGet("with-names")]
//        public IActionResult GetAvailabilityWithNames()
//        {
//            try
//            {
//                var enriched = _service.GetAvailabilityWithNames();
//                return Ok(enriched);
//            }
//            catch (AvailabilityNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//        }

//        [HttpPost]
//        public IActionResult Add([FromBody] Availability availability)
//        {
//            try
//            {
//                _service.Add(availability);
//                return CreatedAtAction(nameof(GetById), new { id = availability.AvailabilityId }, "Availability added successfully");
//            }
//            catch (AvailabilityNullException ex)
//            {
//                return BadRequest(ex.Message);
//            }
//            catch (InvalidAvailabilityTimeException ex)
//            {
//                return BadRequest(ex.Message);
//            }
//            catch (DoctorNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//            catch (LocationNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//            catch (DoctorAndLocationNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//            catch (InvalidDoctorLocationLinkException ex)
//            {
//                return BadRequest(ex.Message);
//            }
//            catch (AvailabilityConflictException ex)
//            {
//                return Conflict(ex.Message);
//            }
//            catch (DoctorDoubleBookedAcrossLocationsException ex)
//            {
//                return Conflict(ex.Message);
//            }
//        }

//        [HttpGet]
//        public IActionResult GetAll() => Ok(_service.GetAll());

//        [HttpGet("{id}")]
//        public IActionResult GetById(int id)
//        {
//            try
//            {
//                return Ok(_service.GetById(id));
//            }
//            catch (AvailabilityNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//        }

//        [HttpPut("{id}")]
//        public IActionResult Update(int id, [FromBody] Availability availability)
//        {
//            try
//            {
//                availability.AvailabilityId = id;
//                _service.Update(availability);
//                return Ok("Availability updated successfully.");
//            }
//            catch (AvailabilityNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//            catch (DoctorNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//            catch (LocationNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//            catch (InvalidAvailabilityTimeException ex)
//            {
//                return BadRequest(ex.Message);
//            }
//            catch (InvalidDoctorLocationLinkException ex)
//            {
//                return BadRequest(ex.Message);
//            }
//        }

//        [HttpDelete("{id}")]
//        public IActionResult Delete(int id)
//        {
//            try
//            {
//                _service.Delete(id);
//                return Ok("Availability deleted successfully.");
//            }
//            catch (AvailabilityNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//        }

//        [HttpGet("search/doctor_id")]
//        public IActionResult SearchByDoctorId([FromQuery] int doctorId)
//        {
//            try
//            {
//                return Ok(_service.SearchByDoctorId(doctorId));
//            }
//            catch (DoctorAvailabilityNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//        }

//        [HttpGet("search/location_id")]
//        public IActionResult SearchByLocationId([FromQuery] int locationId)
//        {
//            try
//            {
//                return Ok(_service.SearchByLocationId(locationId));
//            }
//            catch (LocationNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//        }

//        [HttpGet("search/locationid-doctorid")]
//        public IActionResult SearchByLocationAndDoctorId([FromQuery] int locationId, [FromQuery] int doctorId)
//        {
//            try
//            {
//                var results = _service.SearchByLocationAndDoctorId(locationId, doctorId);
//                return Ok(results);
//            }
//            catch (DoctorLocationAvailabilityNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//        }

//        [HttpGet("search/date-doctorid")]
//        public IActionResult SearchByDateAndDoctorId([FromQuery] DateTime date, [FromQuery] int doctorId)
//        {
//            try
//            {
//                var results = _service.SearchByDateAndDoctorId(date, doctorId);
//                return Ok(results);
//            }
//            catch (DateDoctorAvailabilityNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//        }

//        [HttpGet("search/date-doctorid-locationid")]
//        public IActionResult SearchByDateDoctorLocation([FromQuery] DateTime date, [FromQuery] int doctorId, [FromQuery] int locationId)
//        {
//            try
//            {
//                var results = _service.SearchByDateDoctorLocation(date, doctorId, locationId);
//                return Ok(results);
//            }
//            catch (DateDoctorLocationAvailabilityNotFoundException ex)
//            {
//                return NotFound(ex.Message);
//            }
//        }
//    }
//}