using HospitalAppointment.Models;

namespace HospitalAppointment.Repository
{
    public interface IUser
    {
        bool Exists(string email);
        User Register(User us1);
        void AddDoctor(Doctor doctor);
        List<User> GetAllUsers();
        User GetUserById(int id);
        User GetUserByEmail(string email);
        int UpdateUser(int id, User user);
        int DeleteUser(int id);
        User GetByCredentials(string email, string password);
        void AddPatient(Patient patient);

        Task<User> GetUserByEmailAsync(string email);
        Task<bool> UpdatePasswordAsync(string email, string newPasswordHash);
    }
}
