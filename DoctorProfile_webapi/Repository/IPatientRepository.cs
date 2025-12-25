using HospitalAppointment.Models;

namespace HospitalAppointment.Repository
{
    public interface IPatientRepository
    {
        public List<Patient> GetAllPatients();
        public Patient GetPatientById(int patient_id);
        public Patient GetPatientByUserId(int userId);
        public int AddPatient(Patient patient);
        public int UpdatePatient(int id, Patient patient);
        public int DeletePatientById(int patient_id);
    }
}