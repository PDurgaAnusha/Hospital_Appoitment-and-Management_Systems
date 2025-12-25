//using Appointment_Booking.Services;
using HospitalAppointment.Services;
using HospitalAppointment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HospitalAppointment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("MycorsPolicy")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _service;
        private readonly Appointment_BookingContext _context;

        public NotificationController(INotificationService service, Appointment_BookingContext context)
        {
            _service = service;
            _context = context;
        }

        [HttpGet("{userId}")]
        public IActionResult GetNotifications(int userId)
        {
            var notifications = _service.GetUserNotifications(userId);
            return Ok(notifications);
        }

        [HttpGet("current")]
        //[Authorize(Roles = "Patient")]
        public IActionResult GetCurrentUserNotifications()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return BadRequest("Invalid user ID in token");
                }

                var notifications = _service.GetUserNotifications(userId);
                return Ok(notifications);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to fetch notifications", details = ex.Message });
            }
        }

        [HttpPost("booked")]
        public IActionResult CreateNotificationOnAppointmentBooked([FromQuery] int appointmentId)
        {
            _service.CreateNotificationOnAppointmentBooked(appointmentId);
            return Ok("Notification for appointment booking created.");
        }

        [HttpPost("cancelled-by-doctor")]
        public IActionResult CreateNotificationOnAppointmentCancelledByDoctor([FromQuery] int appointmentId)
        {
            _service.CreateNotificationOnAppointmentCancelledByDoctor(appointmentId);
            return Ok("Notification for cancellation by doctor created.");
        }

        [HttpPost("cancelled-by-patient")]
        public IActionResult CreateNotificationOnAppointmentCancelledByPatient([FromQuery] int appointmentId)
        {
            _service.CreateNotificationOnAppointmentCancelledByPatient(appointmentId);
            return Ok("Notification for cancellation by patient created.");
        }

        [HttpPut("read/{id}")]
        public IActionResult MarkAsRead(int id)
        {
            _service.MarkAsRead(id);
            return Ok("Notification status updated to read.");
        }

        [HttpPost("test")]
        //[Authorize(Roles = "Patient")]
        public IActionResult CreateTestNotification()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return BadRequest("Invalid user ID in token");
                }

                var notification = new Notification
                {
                    UserId = userId,
                    Message = "Test notification - Your appointment system is working!",
                    CreatedAt = DateTime.Now,
                    Read = false
                };

                var repo = new NotificationRepository(_context);
                repo.AddNotification(notification);

                return Ok("Test notification created");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}