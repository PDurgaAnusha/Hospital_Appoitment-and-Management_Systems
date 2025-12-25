using HospitalAppointment.Models;
using System.Collections.Generic;

namespace HospitalAppointment.Repository
{
    public interface IDoctorRepository
    {
        void CreateDoctor(Doctor doctor);
        Doctor GetDoctorById(int id);
        Doctor GetDoctorByUserId(int userId);
        IEnumerable<Doctor> GetAllDoctors();
        void UpdateDoctor(Doctor doctor);
        void DeleteDoctor(int id);
        bool ExistsByName(string name);
        IEnumerable<object> SearchDoctorsByLocationAndSpecialty(string locationName, string specialty);
        void UpdateDoctorByName(string name, Doctor doctor);
        void DeleteDoctorByName(string name);
        bool UpdateProfileImage(int doctorId, string imagePath);
    }
}