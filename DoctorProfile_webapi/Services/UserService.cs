using HospitalAppointment.Auth;
using HospitalAppointment.Models;
using HospitalAppointment.Repository;
using static HospitalAppointment.Exceptions.Exceptions;

namespace HospitalAppointment.Services
{
    public class UserService : IUserService
    {
        public readonly IUser repo;
        public readonly ITokenService _tokenService;
        public UserService(IUser userrepo, ITokenService tokenService)
        {
            repo = userrepo;
            _tokenService = tokenService;
        }

        public string Register(User user)
        {
            if (repo.Exists(user.Email))
                return "Email or phone already registered";

            repo.Register(user);
            return "User registered successfully";
        }

        public LoginResponse Log(LoginRequest request)
        {
            var user = repo.GetByCredentials(request.Email, request.Password);
            if (user == null) return null;

            var token = _tokenService.CreateToken(user);

            return new LoginResponse
            {
                Token = token,
                Role = user.Role
            };
        }


        public List<User> GetAllUsers()
        {

            return repo.GetAllUsers();
        }

        public int DeleteUser(int id)
        {
            if (repo.GetUserById(id) == null)
            {

                throw new UserIdAlreadyExistsException($"User with user id {id} does not exists");
            }
            return repo.DeleteUser(id);
        }
        public User GetUserById(int id) { return repo.GetUserById(id); }
        public int UpdateUser(int id, User user)
        {
            if (repo.GetUserById(id) == null)
            {
                throw new UserIdAlreadyExistsException();
            }
            return repo.UpdateUser(id, user);
        }

        public async Task<string> ResetPasswordAsync(string email, string newPassword)
        {
            var user = await repo.GetUserByEmailAsync(email);
            if (user == null)
                return "User not found";

            // Hash the new password (replace with your actual hashing logic)
            var hashedPassword = newPassword; // Ideally use a password hasher here

            var result = await repo.UpdatePasswordAsync(email, hashedPassword);
            return result ? "Password updated successfully" : "Password update failed";
        }

    }
}