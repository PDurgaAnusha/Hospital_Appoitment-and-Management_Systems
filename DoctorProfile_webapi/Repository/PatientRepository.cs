using HospitalAppointment.Models;
using HospitalAppointment.Repository;

namespace HospitalAppointment.Repository
{
    public class PatientRepository : IPatientRepository
    {
        private readonly Appointment_BookingContext _context;

        public PatientRepository(Appointment_BookingContext context)
        {
            _context = context;
        }

        public List<Patient> GetAllPatients()
        {
            return _context.Patient.ToList();
        }

        public Patient GetPatientById(int patient_id)
        {
            return _context.Patient.FirstOrDefault(p => p.PatientId == patient_id);
        }

        public Patient GetPatientByUserId(int userId)
        {
            return _context.Patient.FirstOrDefault(p => p.UserId == userId);
        }

        public int AddPatient(Patient patient)
        {
            _context.Patient.Add(patient);
            return _context.SaveChanges();
        }

        public int UpdatePatient(int id, Patient updatedPatient)
        {
            var existingPatient = _context.Patient.Find(id);
            if (existingPatient == null) return 0;

            existingPatient.Name = updatedPatient.Name;
            existingPatient.Phone = updatedPatient.Phone;
            existingPatient.Gender = updatedPatient.Gender;
            existingPatient.Dob = updatedPatient.Dob;
            existingPatient.Address = updatedPatient.Address;
            existingPatient.UserId = updatedPatient.UserId;

            return _context.SaveChanges();
        }

        public int DeletePatientById(int patient_id)
        {
            var patient = _context.Patient.Find(patient_id);
            if (patient == null) return 0;

            _context.Patient.Remove(patient);
            return _context.SaveChanges();
        }
    }
}