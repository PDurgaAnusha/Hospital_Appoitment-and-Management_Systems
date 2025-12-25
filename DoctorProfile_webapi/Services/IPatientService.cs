using HospitalAppointment.Models;

namespace HospitalAppointment.Services
{
    public interface IPatientService
    {
        List<Patient> GetAllPatients();
        Patient GetPatientById(int patient_id);
        Patient GetPatientByUserId(int userId);
        int AddPatient(Patient patient);
        int UpdatePatient(int id, Patient patient);
        int DeletePatientById(int patient_id);
    }
}