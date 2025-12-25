using HospitalAppointment.Exceptions;
using HospitalAppointment.Models;
using static HospitalAppointment.Repository.AppointmentRepository;

namespace HospitalAppointment.Repository
{

    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly Appointment_BookingContext _context;

        public AppointmentRepository(Appointment_BookingContext context)
        {
            _context = context;
        }

        public IEnumerable<Appointment> GetAllAppointments()
        {
            return _context.Appointment.ToList();
        }

        public Appointment GetAppointmentById(int appointmentId)
        {
            return _context.Appointment.FirstOrDefault(a => a.AppointmentId == appointmentId);
        }

        public IEnumerable<object> GetAppointmentsByDoctorId(int doctorId)
        {
            var result = (from a in _context.Appointment
                          join p in _context.Patient on a.PatientId equals p.PatientId
                          join d in _context.Doctors on a.DoctorId equals d.DoctorId
                          where a.DoctorId == doctorId
                          select new
                          {
                              PatientId = p.PatientId,
                              DoctorId = d.DoctorId,
                              PatientName = p.Name,
                              DoctorName = d.Name,
                              AppointmentId = a.AppointmentId,
                              AppointmentDate = a.AppointmentDate,
                              AppointmentTime = a.AppointmentTime,
                              Status = a.Status.ToString(),
                              Concern = a.Concern
                          }).ToList();

            return result;
        }

        public IEnumerable<object> GetAppointmentsByPatientId(int patientId)
        {
            var result = (from a in _context.Appointment
                          join p in _context.Patient on a.PatientId equals p.PatientId
                          join d in _context.Doctors on a.DoctorId equals d.DoctorId
                          where a.PatientId == patientId
                          select new
                          {
                              PatientName = p.Name,
                              PatientId = p.PatientId,
                              DoctorId = d.DoctorId,
                              DoctorName = d.Name,
                              AppointmentId = a.AppointmentId,
                              AppointmentDate = a.AppointmentDate,
                              AppointmentTime = a.AppointmentTime,
                              Status = a.Status.ToString(),
                              Concern = a.Concern
                          }).ToList();

            return result;
        }


        public Appointment BookAppointment(Appointment appointment)
        {
            var availability = _context.Availability.FirstOrDefault(a => a.AvailabilityId == appointment.AvailabilityId);

            if (availability == null || availability.Status == Availability.AvailabilityStatus.Unavailable)
            {

                throw new SlotUnavailableException();
            }

            availability.Status = Availability.AvailabilityStatus.Unavailable;
            _context.Availability.Update(availability);

            _context.Appointment.Add(appointment);

            _context.SaveChanges();
            return appointment;
        }

        public Appointment ChangeStatusToCompleted(int appointmentId)
        {
            var appointment = GetAppointmentById(appointmentId);
            if (appointment != null && appointment.Status == Appointment.AppointmentStatus.Booked)
            {
                appointment.Status = Appointment.AppointmentStatus.Completed;
                _context.SaveChanges();
            }
            return appointment;
        }

        public Appointment CancelledByDoctor(int appointmentId)
        {
            var appointment = GetAppointmentById(appointmentId);
            if (appointment != null && appointment.Status == Appointment.AppointmentStatus.Booked)
            {
                appointment.Status = Appointment.AppointmentStatus.CancelledByDoctor;
                _context.SaveChanges();
            }
            return appointment;
        }

        public Appointment CancelledByPatient(int appointmentId)
        {
            var appointment = GetAppointmentById(appointmentId);
            if (appointment != null && appointment.Status == Appointment.AppointmentStatus.Booked)
            {
                appointment.Status = Appointment.AppointmentStatus.CancelledByPatient;
                _context.SaveChanges();
            }

            var availability = _context.Availability.FirstOrDefault(a => a.AvailabilityId == appointment.AvailabilityId);

            //status change
            if (availability != null)
            {
                availability.Status = Availability.AvailabilityStatus.Available;
                _context.Availability.Update(availability);
            }

            return appointment;
        }
    }
}
