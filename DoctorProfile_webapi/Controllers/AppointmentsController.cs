using HospitalAppointment.Aspects;
using HospitalAppointment.Models;
using HospitalAppointment.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppointment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ExceptionHandler]
    [EnableCors("MycorsPolicy")]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _service;
        private readonly Appointment_BookingContext _context;

        public AppointmentController(Appointment_BookingContext context, IAppointmentService service)
        {
            _context = context;
            _service = service;
        }

        [HttpGet]
        //[Authorize(Roles = "Doctor,Patient")]
        public IActionResult GetAppointments()
        {
            var appointments = _service.GetAppointments();
            return Ok(appointments);
        }

        [HttpGet("{id}")]
       // [Authorize(Roles = "Doctor,Patient")]
        public IActionResult GetAppointment(int id)
        {
            var appointment = _service.GetAppointmentById(id);
            return Ok(appointment);
        }

        [HttpGet("doctor/{doctorId}")]
       // [Authorize(Roles = "Doctor")]
        public IActionResult GetAppointmentsByDoctorId(int doctorId)
        {
            var appointments = _service.GetAppointmentsByDoctorId(doctorId);
            return Ok(appointments);
        }

        [HttpGet("patient/{patientId}")]
        //[Authorize(Roles = "Patient")]
        public IActionResult GetAppointmentsByPatientId(int patientId)
        {
            var appointments = _service.GetAppointmentsByPatientId(patientId);
            return Ok(appointments);
        }

        [HttpPost("book")]
        //[Authorize(Roles = "Patient")]
        public IActionResult BookAppointment([FromBody] Appointment appointment)
        {
            var result = _service.BookAppointment(appointment);
            return Ok(new { Message = "Appointment booked successfully.", AppointmentId = result.AppointmentId });
        }

        [HttpPut("complete/{id}")]
        //[Authorize(Roles = "Doctor")]
        public IActionResult ChangeStatusToCompleted(int id)
        {
            var updated = _service.ChangeStatusToCompleted(id);
            return Ok("Appointment marked as completed.");
        }

        [HttpPut("cancel/doctor/{id}")]
        //[Authorize(Roles = "Doctor")]
        public IActionResult CancelledByDoctor(int id)
        {
            var updated = _service.CancelledByDoctor(id);
            return Ok("Appointment cancelled by doctor.");
        }

        [HttpPut("cancel/patient/{id}")]
        //[Authorize(Roles = "Patient")]
        public IActionResult CancelledByPatient(int id)
        {
            var updated = _service.CancelledByPatient(id);
            return Ok("Appointment cancelled by patient.");
        }

        [HttpGet("doctor/summary/{doctorId}")]
        //[Authorize(Roles = "Doctor")]
        public IActionResult GetDoctorDailySummary(int doctorId)
        {
            var today = DateTime.Today;

            var totalAppointments = _context.Appointment
                .Count(a => a.DoctorId == doctorId && a.AppointmentDate == today);

            var completedAppointments = _context.Appointment
                .Count(a => a.DoctorId == doctorId && a.AppointmentDate == today && a.Status == Appointment.AppointmentStatus.Completed);

            var remainingAppointments = _context.Appointment
                .Count(a => a.DoctorId == doctorId && a.AppointmentDate == today && a.Status == Appointment.AppointmentStatus.Booked);

            return Ok(new
            {
                TotalAppointments = totalAppointments == 0 ? "No appointments for today." : totalAppointments.ToString(),
                CompletedAppointments = completedAppointments,
                RemainingAppointments = remainingAppointments,
            });
        }

        [HttpGet("GetDoctorSummaryByDate")]
        //[Authorize(Roles = "Doctor")]
        public IActionResult GetDoctorSummaryByDate(int doctorId, DateTime date)
        {
            var totalAppointments = _context.Appointment
                .Count(a => a.DoctorId == doctorId && a.AppointmentDate.Date == date.Date);

            var completedAppointments = _context.Appointment
                .Count(a => a.DoctorId == doctorId && a.AppointmentDate.Date == date.Date && a.Status == Appointment.AppointmentStatus.Completed);

            var remainingAppointments = _context.Appointment
                .Count(a => a.DoctorId == doctorId && a.AppointmentDate.Date == date.Date && a.Status == Appointment.AppointmentStatus.Booked);

            return Ok(new
            {
                Date = date.ToString("yyyy-MM-dd"),
                TotalAppointments = totalAppointments == 0 ? "No appointments for this date." : totalAppointments.ToString(),
                CompletedAppointments = completedAppointments,
                RemainingAppointments = remainingAppointments,
            });
        }
    }
}



//using HospitalAppointment.Aspects;
//using HospitalAppointment.Models;
//using HospitalAppointment.Services;
//using Microsoft.AspNetCore.Cors;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace HospitalAppointment.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    [ExceptionHandler]
//    [EnableCors("MycorsPolicy")]
//    public class AppointmentController : ControllerBase
//    {
//        private readonly IAppointmentService _service;
//        private readonly Appointment_BookingContext _context;

//        public AppointmentController(Appointment_BookingContext context, IAppointmentService service)
//        {
//            _context = context;
//            _service = service;
//        }

//        [HttpGet]
//        public IActionResult GetAppointments()
//        {
//            var appointments = _service.GetAppointments();
//            return Ok(appointments);
//        }

//        [HttpGet("{id}")]
//        public IActionResult GetAppointment(int id)
//        {
//            var appointment = _service.GetAppointmentById(id);
//            return Ok(appointment);
//        }

//        //[Authorize[Role="Doctor"]]

//        [HttpGet("doctor/{doctorId}")]
//        public IActionResult GetAppointmentsByDoctorId(int doctorId)
//        {
//            var appointments = _service.GetAppointmentsByDoctorId(doctorId);
//            return Ok(appointments);
//        }

//        //[Authorize[Role="Patient"]]

//        [HttpGet("patient/{patientId}")]
//        public IActionResult GetAppointmentsByPatientId(int patientId)
//        {
//            var appointments = _service.GetAppointmentsByPatientId(patientId);
//            return Ok(appointments);
//        }

//        //[Authorize[Role="Patient"]]
//        [HttpPost("book")]
//        public IActionResult BookAppointment([FromBody] Appointment appointment)
//        {
//            var result = _service.BookAppointment(appointment);
//            return Ok(new { Message = "Appointment booked successfully.", AppointmentId = result.AppointmentId });
//        }

//        [HttpPut("complete/{id}")]
//        public IActionResult ChangeStatusToCompleted(int id)
//        {
//            var updated = _service.ChangeStatusToCompleted(id);
//            return Ok("Appointment marked as completed.");
//        }

//        //[Authorize[Role="Doctor"]]
//        [HttpPut("cancel/doctor/{id}")]
//        public IActionResult CancelledByDoctor(int id)
//        {
//            var updated = _service.CancelledByDoctor(id);
//            return Ok("Appointment cancelled by doctor.");
//        }

//        //[Authorize[Role="Patient"]]
//        [HttpPut("cancel/patient/{id}")]
//        public IActionResult CancelledByPatient(int id)
//        {
//            var updated = _service.CancelledByPatient(id);
//            return Ok("Appointment cancelled by patient.");
//        }

//        //[Authorize[Role="Doctor"]]
//        [HttpGet("doctor/summary/{doctorId}")]
//        public IActionResult GetDoctorDailySummary(int doctorId)
//        {
//            var today = DateTime.Today;

//            var totalAppointments = _context.Appointment
//                .Count(a => a.DoctorId == doctorId && a.AppointmentDate == today);

//            var completedAppointments = _context.Appointment
//                .Count(a => a.DoctorId == doctorId && a.AppointmentDate == today && a.Status == Appointment.AppointmentStatus.Completed);

//            var remainingAppointments = _context.Appointment
//                .Count(a => a.DoctorId == doctorId && a.AppointmentDate == today && a.Status == Appointment.AppointmentStatus.Booked);

//            return Ok(new
//            {
//                TotalAppointments = totalAppointments == 0 ? "No appointments for today." : totalAppointments.ToString(),
//                CompletedAppointments = completedAppointments,
//                RemainingAppointments = remainingAppointments,
//            });
//        }

//        [HttpGet("GetDoctorSummaryByDate")]
//        public IActionResult GetDoctorSummaryByDate(int doctorId, DateTime date)
//        {
//            var totalAppointments = _context.Appointment
//                .Count(a => a.DoctorId == doctorId && a.AppointmentDate.Date == date.Date);

//            var completedAppointments = _context.Appointment
//                .Count(a => a.DoctorId == doctorId && a.AppointmentDate.Date == date.Date && a.Status == Appointment.AppointmentStatus.Completed);

//            var remainingAppointments = _context.Appointment
//                .Count(a => a.DoctorId == doctorId && a.AppointmentDate.Date == date.Date && a.Status == Appointment.AppointmentStatus.Booked);

//            return Ok(new
//            {
//                Date = date.ToString("yyyy-MM-dd"),
//                TotalAppointments = totalAppointments == 0 ? "No appointments for this date." : totalAppointments.ToString(),
//                CompletedAppointments = completedAppointments,
//                RemainingAppointments = remainingAppointments,
//            });
//        }
//    }
//}

