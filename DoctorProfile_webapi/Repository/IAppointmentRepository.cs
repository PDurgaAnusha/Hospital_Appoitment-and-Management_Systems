using HospitalAppointment.Models;

namespace HospitalAppointment.Repository
{
    public interface IAppointmentRepository
    {
        IEnumerable<Appointment> GetAllAppointments();
        Appointment GetAppointmentById(int appointmentId);
        IEnumerable<object> GetAppointmentsByDoctorId(int doctorId);
        IEnumerable<object> GetAppointmentsByPatientId(int patientId);
        Appointment BookAppointment(Appointment appointment);
        Appointment ChangeStatusToCompleted(int appointmentId);
        Appointment CancelledByDoctor(int appointmentId);
        Appointment CancelledByPatient(int appointmentId);
    }
}

