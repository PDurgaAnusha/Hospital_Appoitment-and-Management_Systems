using HospitalAppointment.Models;
using HospitalAppointment.Models;

//using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;

//using webapi.Model;
//using webapi.Models;

namespace HospitalAppointment.Services
{
    public interface IUserService
    {
        string Register(User us);
        List<User> GetAllUsers();
        //int AddUser(User user);
        User GetUserById(int id);
        int UpdateUser(int id, User updatedUser);
        int DeleteUser(int id);
        LoginResponse Log(LoginRequest request);
        Task<string> ResetPasswordAsync(string email, string newPassword);
    }


}