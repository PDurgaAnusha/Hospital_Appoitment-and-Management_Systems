using HospitalAppointment.Exceptions;
using HospitalAppointment.Models;
using HospitalAppointment.Repository;
using System.Collections.Generic;
using System.Linq;

namespace HospitalAppointment.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _repo;

        public DoctorService(IDoctorRepository repo)
        {
            _repo = repo;
        }

        public void CreateDoctor(Doctor doctor)
        {
            if (_repo.ExistsByName(doctor.Name))
                throw new DoctorAlreadyExistsException(doctor.Name);

            try
            {
                _repo.CreateDoctor(doctor);
            }
            catch (Exception ex)
            {
                throw new DoctorCreationException(ex.Message);
            }
        }

        public Doctor GetDoctorById(int id)
        {
            var doctor = _repo.GetDoctorById(id);
            if (doctor == null)
                throw new DoctorNotFoundException(id);

            return doctor;
        }

        public Doctor GetDoctorByUserId(int userId)
        {
            var doctor = _repo.GetDoctorByUserId(userId);
            if (doctor == null)
                throw new DoctorNotFoundException($"Doctor with UserId {userId} not found");

            return doctor;
        }

        public IEnumerable<Doctor> GetAllDoctors() => _repo.GetAllDoctors();

        public void UpdateDoctor(Doctor doctor)
        {
            if (_repo.GetDoctorById(doctor.DoctorId) == null)
                throw new DoctorNotFoundException(doctor.DoctorId);

            try
            {
                _repo.UpdateDoctor(doctor);
            }
            catch (Exception)
            {
                throw new DoctorUpdateException(doctor.DoctorId);
            }
        }

        public void DeleteDoctor(int id)
        {
            if (_repo.GetDoctorById(id) == null)
                throw new DoctorNotFoundException(id);

            try
            {
                _repo.DeleteDoctor(id);
            }
            catch (Exception)
            {
                throw new DoctorDeletionException(id);
            }
        }

        public IEnumerable<object> SearchDoctorsByLocationAndSpecialty(string locationName, string specialty)
        {
            var doctors = _repo.SearchDoctorsByLocationAndSpecialty(locationName, specialty);
            if (!doctors.Any())
                throw new DoctorSearchException($"No doctors found in '{locationName}' with specialty '{specialty}'.");

            return doctors;
        }

        public void DeleteDoctorByName(string name)
        {
            if (!_repo.ExistsByName(name))
                throw new DoctorNotFoundException(name);

            try
            {
                _repo.DeleteDoctorByName(name);
            }
            catch (Exception)
            {
                throw new DoctorDeletionException(name);
            }
        }

        public void UpdateDoctorByName(string name, Doctor doctor)
        {
            if (!_repo.ExistsByName(name))
                throw new DoctorNotFoundException(name);

            try
            {
                _repo.UpdateDoctorByName(name, doctor);
            }
            catch (Exception)
            {
                throw new DoctorUpdateException(name);
            }
        }

        public string UploadProfileImage(int doctorId, IFormFile image)
        {
            if (image == null || image.Length == 0)
                return "No image provided";

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(image.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
                return "Invalid file type";

            var fileName = $"doctor_{doctorId}_{Guid.NewGuid()}{extension}";
            var uploadsFolder = Path.Combine("wwwroot", "images", "doctors");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                image.CopyTo(stream);
            }

            var imageUrl = $"/images/doctors/{fileName}";
            var result = _repo.UpdateProfileImage(doctorId, imageUrl);

            return result ? "Image uploaded successfully" : "Failed to update profile";
        }
    }
}