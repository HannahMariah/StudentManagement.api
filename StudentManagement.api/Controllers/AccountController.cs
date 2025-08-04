using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Entity.Dto;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StudentManagement.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;

        public AccountController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }


        [HttpPost("Authenticate")]
        public async Task<IActionResult> Authenticate(UserInfoRequestDto request)
        {
            if (request == null)
            {
                return BadRequest("Fill all fields correctly");
            }

            var user = await _userManager.FindByNameAsync(request.UserName);
            var result = await _userManager.CheckPasswordAsync(user, request.Password);

            if (result)
            {
                var roles = await _userManager.GetRolesAsync(user);

                return Ok(new
                {
                    user.Id,
                    user.UserName,
                    user.Email,
                    Role = roles 
                });
            }

            return BadRequest("Invalid Credentials");
        }




        [HttpPost("RegisterAdmin")]
        public async Task<IActionResult> Register(RegisterInfoDto request)
        {
            var result = new Results<object>();

            //checking if fields are empty
            if (request == null)
            {
                result.Errors.Add(new Errors
                {
                    Id = 1,
                    ErrorCode = 400,
                    ErrorMessage = "Please fill all fields correctly"
                });
                return BadRequest(result);
            }

            //checking if passwords match
            if (request.Password != request.ConfirmPassword)
            {
                result.Errors.Add(new Errors
                {
                    Id = 2,
                    ErrorCode = 400,
                    ErrorMessage = "Passwords do not match!"
                });
                return BadRequest(result);
            }

            //checking if username already exists
            var existingUser = await _userManager.FindByNameAsync(request.UserName);
            if (existingUser != null)
            {
                result.Errors.Add(new Errors
                {
                    Id = 3,
                    ErrorCode = 409,
                    ErrorMessage = "Username is already taken"
                });
                return BadRequest(result);
            }

            //creating new user
            var user = new IdentityUser
            {
                UserName = request.UserName
            };

            var creationResult = await _userManager.CreateAsync(user, request.Password);

            if (creationResult.Succeeded)
            {
                var roleResult = await _userManager.AddToRoleAsync(user, "Admin");
                if (!roleResult.Succeeded)
                {
                    result.Errors.Add(new Errors
                    {
                        Id = 4,
                        ErrorCode = 500,
                        ErrorMessage = "User created but failed to assign role"
                    });
                    return StatusCode(500, result);
                }

                result.Response = new
                {
                    message = "User registered successfully",
                    userId = user.Id,
                    userName = user.UserName
                };
                return Ok(result);
            }

            return BadRequest(result);
        }




        [HttpPost("RegisterUser")]
        public async Task<IActionResult> RegisterUser(RegisterInfoDto request)
        {
            var result = new Results<object>();

            //checking if fields are empty
            if (request == null)
            {
                result.Errors.Add(new Errors
                {
                    Id = 1,
                    ErrorCode = 400,
                    ErrorMessage = "Please fill all fields correctly"
                });
                return BadRequest(result);
            }

            //checking if passwords match
            if (request.Password != request.ConfirmPassword)
            {
                result.Errors.Add(new Errors
                {
                    Id = 2,
                    ErrorCode = 400,
                    ErrorMessage = "Passwords do not match!"
                });
                return BadRequest(result);
            }

            //checking if username already exists
            var existingUser = await _userManager.FindByNameAsync(request.UserName);
            if (existingUser != null)
            {
                result.Errors.Add(new Errors
                {
                    Id = 3,
                    ErrorCode = 409,
                    ErrorMessage = "Username is already taken"
                });
                return BadRequest(result);
            }

            //creating new user
            var user = new IdentityUser
            {
                UserName = request.UserName
            };

            var creationResult = await _userManager.CreateAsync(user, request.Password);

            if (creationResult.Succeeded)
            {
                var roleResult = await _userManager.AddToRoleAsync(user, "Student");
                if (!roleResult.Succeeded)
                {
                    result.Errors.Add(new Errors
                    {
                        Id = 4,
                        ErrorCode = 500,
                        ErrorMessage = "User created but failed to assign role"
                    });
                    return StatusCode(500, result);
                }

                result.Response = new
                {
                    message = "User registered successfully",
                    userId = user.Id,
                    userName = user.UserName
                };
                return Ok(result);
            }

            return BadRequest(result);
        }
    }
}
