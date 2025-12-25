//using System;
//using System.Collections.Generic;
//using System.Linq;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using HospitalAppointment.Models;
using HospitalAppointment.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace HospitalAppointment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("MycorsPolicy")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]

        public IActionResult Register([FromBody] User us)

        {
            if (string.IsNullOrWhiteSpace(us.Role))
            {
                return BadRequest("Role is required.");
            }


            var roleInput = us.Role.Trim();


            var allowedRoles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Doctor", "Patient", "Admin"
            };

            if (allowedRoles.Contains(roleInput))
            {

                us.Role = char.ToUpper(roleInput[0]) + roleInput.Substring(1).ToLower();

                var result = _userService.Register(us);

                if (result.Contains("already"))
                    return Conflict(result);

                return StatusCode(201, result);
            }
            else
            {
                return BadRequest("Invalid role. Allowed roles are Doctor, Patient, or Admin.");
            }
        }

        //[AllowAnonymous]
        [HttpPost("login")]

        public IActionResult Login([FromBody] LoginRequest usLog)

        {

            var result = _userService.Log(usLog);

            return Ok(new { Token = result }); // result is the token

        }


        //[Authorize(Roles = "Doctor")]
        [HttpGet]
        public IActionResult GetAllUsers()

        {
            var users = _userService.GetAllUsers();
            return Ok(users);
        }


        //[Authorize(Roles = "Patient")]
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var result = _userService.DeleteUser(id);
            if (result == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            return NoContent();
        }
        //[Authorize(Roles = "Patient")]
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, User updatedUser)
        {
            if (updatedUser == null || string.IsNullOrEmpty(updatedUser.Email) || string.IsNullOrEmpty(updatedUser.Password))
            {
                return BadRequest("Email and Password are required.");
            }

            var result = _userService.UpdateUser(id, updatedUser);
            if (result == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            return Ok(result);
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] PasswordResetRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.NewPassword))
            {
                return BadRequest("Email and new password are required.");
            }

            var result = await _userService.ResetPasswordAsync(request.Email, request.NewPassword);
            if (result == "User not found")
            {
                return NotFound(result);
            }

            return Ok(result);
        }
    }
}