using HospitalAppointment.Models;
using System.Collections.Generic;

namespace HospitalAppointment.Services
{
    public interface IDoctorService
    {
        void CreateDoctor(Doctor doctor);
        Doctor GetDoctorById(int id);
        Doctor GetDoctorByUserId(int userId);
        IEnumerable<Doctor> GetAllDoctors();
        void UpdateDoctor(Doctor doctor);
        void DeleteDoctor(int id);
        IEnumerable<object> SearchDoctorsByLocationAndSpecialty(string locationName, string specialty);
        void UpdateDoctorByName(string name, Doctor doctor);
        void DeleteDoctorByName(string name);
        string UploadProfileImage(int doctorId, IFormFile image);
    }
}