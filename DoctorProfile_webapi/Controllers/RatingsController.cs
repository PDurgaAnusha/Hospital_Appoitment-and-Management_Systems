using HospitalAppointment.Models;
using HospitalAppointment.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace HospitalAppointment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("MycorsPolicy")]
    public class RatingsController : ControllerBase
    {
        private readonly IRatingService _ratingService;

        public RatingsController(IRatingService ratingService)
        {
            _ratingService = ratingService;
        }

        [HttpGet]
        //[Authorize(Roles = "Doctor,Patient")]
        public IActionResult GetAllRatings()
        {
            var ratings = _ratingService.GetAllRatings();
            return Ok(ratings);
        }

        [HttpGet("doctor/{doctorId}/average")]
        //[Authorize(Roles = "Doctor,Patient")]
        public IActionResult GetAverageRatingByDoctorId(int doctorId)
        {
            var averageRating = _ratingService.GetAverageRatingByDoctorId(doctorId);
            if (averageRating == null)
            {
                return Ok("Ratings not available yet");
            }

            return Ok(new { DoctorId = doctorId, AverageRating = averageRating });
        }

        [HttpGet("{id}")]
        //[Authorize(Roles = "Doctor,Patient")]
        public IActionResult GetRatingById(int id)
        {
            var rating = _ratingService.GetRatingById(id);
            if (rating == null) return NotFound();
            return Ok(rating);
        }

        [HttpGet("highest-ratings")]
        //[Authorize(Roles = "Doctor,Patient")]
        public IActionResult GetHighestRatings()
        {
            var ratings = _ratingService.GetHighestRatings();
            return Ok(ratings);
        }

        [HttpPost]
        //[Authorize(Roles = "Patient")]
        public IActionResult AddRating([FromBody] Rating rating)
        {
            try
            {
                var id = _ratingService.AddRating(rating);
                return CreatedAtAction(nameof(GetRatingById), new { id }, rating);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        //[Authorize(Roles = "Patient")]
        public IActionResult UpdateRating(int id, [FromBody] Rating rating)
        {
            if (id != rating.RatingId) return BadRequest();

            try
            {
                var updated = _ratingService.UpdateRating(rating);
                if (!updated) return NotFound();
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        //[Authorize(Roles = "Patient")]
        public IActionResult DeleteRating(int id)
        {
            var deleted = _ratingService.DeleteRating(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}


