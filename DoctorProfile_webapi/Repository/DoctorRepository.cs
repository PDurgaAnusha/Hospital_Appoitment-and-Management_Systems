using HospitalAppointment.Exceptions;
using HospitalAppointment.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace HospitalAppointment.Repository
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly Appointment_BookingContext _context;

        public DoctorRepository(Appointment_BookingContext context)
        {
            _context = context;
        }

        public void CreateDoctor(Doctor doctor)
        {
            _context.Doctors.Add(doctor);
            _context.SaveChanges();
        }

        public Doctor GetDoctorById(int id) =>
            _context.Doctors.FirstOrDefault(d => d.DoctorId == id);

        public Doctor GetDoctorByUserId(int userId) =>
            _context.Doctors.FirstOrDefault(d => d.UserId == userId);

        public IEnumerable<Doctor> GetAllDoctors() =>
            _context.Doctors.ToList();

        public void UpdateDoctor(Doctor doctor)
        {
            var existingDoctor = _context.Doctors.Find(doctor.DoctorId);
            if (existingDoctor == null)
                throw new DoctorNotFoundException(doctor.DoctorId);

            existingDoctor.Name = doctor.Name;
            existingDoctor.Phone = doctor.Phone;
            existingDoctor.Specialization = doctor.Specialization;
            existingDoctor.ExperienceYears = doctor.ExperienceYears;
            existingDoctor.Qualification = doctor.Qualification;
            existingDoctor.Gender = doctor.Gender;
            existingDoctor.UserId = doctor.UserId;

            _context.SaveChanges();
        }

        public void DeleteDoctor(int id)
        {
            var doctor = _context.Doctors.Find(id);
            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
                _context.SaveChanges();
            }
        }

        public bool ExistsByName(string name) =>
            _context.Doctors.Any(d => d.Name.ToLower() == name.ToLower());

        public IEnumerable<object> SearchDoctorsByLocationAndSpecialty(string locationName, string specialty)
        {
            var normalizedSpecialty = specialty.Trim().ToLower();
            var normalizedLocation = locationName.Trim().ToLower();

            var doctors = _context.Doctors
                .Include(d => d.Locations)
                .Where(d =>
                    d.Specialization.ToLower() == normalizedSpecialty &&
                    d.Locations.Any(l => l.City.ToLower() == normalizedLocation))
                .Select(d => new
                {
                    d.ProfileImage,
                    d.DoctorId,
                    d.Name,
                    d.Gender,
                    d.Specialization,
                    d.Qualification,
                    d.Phone,
                    d.Locations
                })
                .ToList<object>();

            return doctors;
        }

        public void UpdateDoctorByName(string name, Doctor doctor)
        {
            var existingDoctor = _context.Doctors.FirstOrDefault(d => d.Name.ToLower() == name.ToLower());
            if (existingDoctor == null)
                throw new DoctorNotFoundException(name);

            existingDoctor.Phone = doctor.Phone;
            existingDoctor.Specialization = doctor.Specialization;
            existingDoctor.ExperienceYears = doctor.ExperienceYears;
            existingDoctor.Qualification = doctor.Qualification;
            existingDoctor.Gender = doctor.Gender;

            _context.SaveChanges();
        }

        public void DeleteDoctorByName(string name)
        {
            var doctor = _context.Doctors.FirstOrDefault(d => d.Name.Trim().ToLower() == name.Trim().ToLower());
            if (doctor == null)
                throw new DoctorNotFoundException(name);

            _context.Doctors.Remove(doctor);
            _context.SaveChanges();
        }

        public bool UpdateProfileImage(int doctorId, string imagePath)
        {
            var doctor = _context.Doctors.Find(doctorId);
            if (doctor == null) return false;

            doctor.ProfileImage = imagePath;
            _context.SaveChanges();
            return true;
        }
    }
}