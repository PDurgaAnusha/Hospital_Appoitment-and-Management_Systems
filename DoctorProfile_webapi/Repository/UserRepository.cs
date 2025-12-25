using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using HospitalAppointment.Models;
using Microsoft.IdentityModel.Tokens;
using static HospitalAppointment.Exceptions.Exceptions;

namespace HospitalAppointment.Repository
{
    public class UserRepository : IUser
    {
        private readonly Appointment_BookingContext _context;

        public UserRepository(Appointment_BookingContext context)
        {
            _context = context;
        }

        public bool Exists(string email)
        {
            return _context.User.Any(u => u.Email == email);
        }

        // ✅ Register user and return the created user with UserId
        public User Register(User user)
        {
            _context.User.Add(user);
            _context.SaveChanges(); // EF will populate user.UserId
            return user;
        }

        // ✅ Add Patient with UserId as PatientId
        public void AddPatient(Patient patient)
        {
            _context.Patient.Add(patient);
            _context.SaveChanges();
        }

        // ✅ Add Doctor with UserId as DoctorId
        public void AddDoctor(Doctor doctor)
        {
            _context.Doctors.Add(doctor);
            _context.SaveChanges();
        }

        public User GetByCredentials(string email, string password)
        {
            return _context.User.FirstOrDefault(u =>
                u.Email == email && u.Password == password);
        }

        public List<User> GetAllUsers()
        {
            return _context.User.ToList();
        }

        public User GetUserById(int id)
        {
            return _context.User.FirstOrDefault(u => u.UserId == id);
        }

        public User GetUserByEmail(string email)
        {
            return _context.User.FirstOrDefault(u => u.Email == email);
        }

        public int UpdateUser(int id, User user)
        {
            var existingUser = _context.User.Find(id);
            if (existingUser == null)
            {
                throw new UserNotFoundException($"User with user id {id} does not exist");
            }

            existingUser.Email = user.Email;
            existingUser.Role = user.Role;
            existingUser.Password = user.Password;

            return _context.SaveChanges();
        }

        public int DeleteUser(int id)
        {
            var existingUser = _context.User.Find(id);
            if (existingUser == null)
            {
                throw new UserNotFoundException($"User with user id {id} does not exist");
            }

            _context.User.Remove(existingUser);
            return _context.SaveChanges();
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await Task.FromResult(_context.User.FirstOrDefault(u => u.Email == email));
        }

        // ✅ New method: Update password by email
        public async Task<bool> UpdatePasswordAsync(string email, string newPasswordHash)
        {
            var user = _context.User.FirstOrDefault(u => u.Email == email);
            if (user == null) return false;

            user.Password = newPasswordHash;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}