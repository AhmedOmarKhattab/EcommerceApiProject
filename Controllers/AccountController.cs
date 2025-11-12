
using BrightMinds.Services.Dtos.IdentityDtos;
using GraduationProject.Errors;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Session17Api.Dtos;
using Session17Api.Dtos.IdentityDtos;
using Session17Api.Helpers;
using Session17Api.Helpers.Emails;
using Session17Api.IServices;
using Session17Api.Models;
using Session17Api.Response;
using Session17Api.SpecificationParams;
using System.Net.NetworkInformation;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

namespace Session17Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInmanager;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager
            , ITokenService tokenService,
            IEmailService emailService,
            IHttpContextAccessor httpContextAccessor,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInmanager = signInManager;
            _tokenService = tokenService;
            _emailService = emailService;
            _httpContextAccessor = httpContextAccessor;
            this._roleManager = roleManager;
        }


        [HttpGet]
        public async Task<ActionResult> GetUsersAsync([FromQuery]UserSpecParams userParams )
        {
            var count = await _userManager.Users
                 .Where(u => string.IsNullOrEmpty(userParams.SearchName) ||
                 (u.FirstName + " " + u.LastName).ToLower().Contains(userParams.SearchName.ToLower()))
                .CountAsync();
            var users = await _userManager.Users
                .Where(u => string.IsNullOrEmpty(userParams.SearchName) ||
                 (u.FirstName + " " + u.LastName).ToLower().Contains(userParams.SearchName.ToLower()))
                .OrderBy(o=>o.Id)
            .Skip((userParams.PageIndex - 1) * userParams.PageSize)
                .Take(userParams.PageSize)
                .ToListAsync();

            var usersWithRoles = users.Select(async user => new
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
        
                Id = user.Id,
                Email = user.Email,
                DisplayName = $"{user.FirstName} {user.LastName}",
                Roles =  await _userManager.GetRolesAsync(user)
            }).Select(t => t.Result).ToList();

            var usersToReturn = usersWithRoles.Adapt<List<UserDetailsDto>>();
            //var usersToReturn = users.AsQueryable().ProjectToType<UserDto>().ToList();  

            return Ok(new
            {
                Messaget = "success",
                Data = new Pagination(userParams.PageSize,userParams.PageIndex,count, usersToReturn)
            });
        }
        [Authorize]
        [HttpGet("UserProfile")]
        public async Task<ActionResult> GetUserAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _userManager.FindByIdAsync(userId);
            if(user==null)
                return NotFound(new ApiResponse(404,"User not found"));
            var userToReturn = user.Adapt<UserDetailsDto>();
            //var usersToReturn = users.AsQueryable().ProjectToType<UserDto>().ToList();  

            return Ok(new
            {
                Messaget = "success",
                Data = userToReturn
            });
        }






        [HttpPost("login")]
        public async Task<ActionResult<UserDetailsDto>> Login([FromBody] LoginDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null)
                return Unauthorized(new ApiResponse(401, "Invalid username or password"));


            var result = await _signInmanager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!result.Succeeded)
                return Unauthorized(new ApiResponse(401, "Invalid username or password"));
            //if (!user.EmailConfirmed)
            //    return Unauthorized(new ApiResponse(401, "email not confirmed"));
            return Ok(new
            {
                message = "success",
                Token = await _tokenService.GenerateToken(user),
                user = new
                {
                    Email = model.Email,
                    DisplayName = $"{user.FirstName} {user.LastName}",
                }
            });
        }



        [HttpPost("register")]
        public async Task<ActionResult<UserDetailsDto>> Register([FromForm] UserRegisterDto model)
        {

            if (CheckUserExist(model.Email).Result.Value)
                return BadRequest(new ApiValidationErrorResponse()
                {
                    Errors = new string[]
                {
                    "Email is already exist"
                }
                });
            var user = new AppUser()
            {
                UserName = model.Email.Split("@")[0],
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,

                PhoneNumber = model.Mobile
            };
          
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return BadRequest(new ApiResponse(400));
            return Ok(new
            {
                message = "success",
                //Token = await _tokenService.GenerateToken(user, _userManager),
                user = new UserDetailsDto()
                {
                    Email = model.Email,
                    DisplayName = $"{model.FirstName} {model.LastName}",
                }
            });
        }
        [HttpPost("authnticate-email")]
        public async Task<ActionResult> AuthnticateEmail([FromBody] CheckEmailDto checkEmail)
        {
            var user = await _userManager.FindByEmailAsync(checkEmail.Email);
            if (user == null)
                return NotFound(new ApiResponse(404, "User not found"));
            if (await _userManager.IsEmailConfirmedAsync(user))
                return BadRequest(new ApiResponse(400, "email is confirmed before"));
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var param = new Dictionary<string, string?>()
          {
              {"token",token },
              {"email",checkEmail.Email}
          };
            var callback = QueryHelpers.AddQueryString(checkEmail.ClientUrl, param);
            var displayName = $"{user.FirstName} {user.LastName}";
            var confirmEmail = new ConfirmEmail(checkEmail.Email, displayName, callback);

            await _emailService.SendEmail(confirmEmail);
            return Ok(new ApiResponse(201));
        }


        [HttpPost("confirm-email")]
        //[HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail(ConfirmEmailDto confirmEmail)
        {
            var user = await _userManager.FindByEmailAsync(confirmEmail.Email);
            if (user == null)
                return NotFound(new ApiResponse(404,"user not found"));
                

            var result = await _userManager.ConfirmEmailAsync(user, confirmEmail.Token);
            if (result.Succeeded)
                return Ok(new ApiResponse(200, "Email confirmed successfully"));



            return BadRequest(new ApiResponse(400, "Invalid email confirmation token"));
            
        }




        [HttpPost("forget-password")]
        public async Task<ActionResult> ForgetPassword([FromBody] CheckEmailDto checkEmail)
        {
            var user = await _userManager.FindByEmailAsync(checkEmail.Email);
            if (user == null)
                return NotFound(new ApiResponse(404));
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var param = new Dictionary<string, string?>()
          {
              {"token",token },
              {"email",checkEmail.Email}
          };
            var callback = QueryHelpers.AddQueryString(checkEmail.ClientUrl, param);
            var displayName = $"{user.FirstName} {user.LastName}";
            var confirmEmail = new ForgetPasswordEmail(checkEmail.Email, displayName, callback);

            await _emailService.SendEmail(confirmEmail);
            return Ok(new ApiResponse(201));
        }


        [HttpPost("reset-password")]
        public async Task<ActionResult> ResetPassword([FromBody] ResetPasswordDto resetPassword)
        {
            var user = await _userManager.FindByEmailAsync(resetPassword.Email);
            if (user == null)
                return NotFound(new ApiResponse(404));
                

            var result = await _userManager.ResetPasswordAsync(user, resetPassword.Token,resetPassword.Password);
            if (result.Succeeded)
                return Ok(new ApiResponse(201, "Password reseted succesfully"));


            return BadRequest(new ApiResponse(400, "an error occured while resetting password"));
         
            
        }





        [HttpGet("check")]
        public async Task<ActionResult<bool>>CheckUserExist([FromQuery]string email)
        {
            return await _userManager.FindByEmailAsync(email) is not null;
        }
        [Authorize]
        [HttpPut()]
        public async Task<ActionResult> UpdateUser( [FromForm] UserUpdateDto user)
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var appUser =await _userManager.FindByIdAsync(userId);   
            if (appUser==null)
                return BadRequest(new ApiResponse(404,"User Not Found"));
    
            appUser.PhoneNumber=user.Mobile;
            appUser.FirstName = user.FirstName;
            appUser.LastName=user.LastName;
          
            await _userManager.UpdateAsync(appUser);

            return Ok(new
            {
                message = "success",
                user = new UserDetailsDto()
                {
                
                    Email = appUser.Email,
                    DisplayName = $"{appUser.FirstName} {appUser.LastName}",
                
                     
                }
            });
        }
        [Authorize]
        [HttpPut("changepassword")]
        public async Task<ActionResult>ChangePassword([FromBody]ChangePasswordDto changePassword)
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user =await _userManager.FindByIdAsync(userId);
            var checkFlag = await _userManager.CheckPasswordAsync(user, changePassword.OldPassword);
            if (!checkFlag)
                return BadRequest(new ApiResponse(400, "Invalid old Password"));
            var result=await _userManager.ChangePasswordAsync(user,changePassword.OldPassword,changePassword.NewPassword);
            if(!result.Succeeded)
                return BadRequest(new ApiResponse(400, "an error occured  while Updating Password"));
           else return Ok(new ApiResponse(200));
        }


        [HttpDelete("{userId}")]
        public async Task<ActionResult>DeleteUser(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return NotFound(new ApiResponse(404));

                var result = await _userManager.DeleteAsync(user);
                if (!result.Succeeded)
                    return BadRequest(new ApiResponse(400));
                return Ok(new ApiResponse(200, "Deleted successfully"));
            }
            catch (Exception ex)
            {
                return BadRequest(new { ex.Message,ex.InnerException });
            }
        }
        [HttpGet("role")]
        public async Task<IActionResult> GetRoles()
        {
            var result = await _roleManager.Roles.ToListAsync();
            return Ok(result);
        }
        [HttpPost("role")]
        public async Task<IActionResult> AddRolesAsync(RoleDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.UserId);
            if (user == null)
                return BadRequest();
            var result = await _userManager.AddToRoleAsync(user, dto.Role);
            if (result.Succeeded)
                return Ok(result);
            return BadRequest();
        }
        [HttpDelete("role")]
        public async Task<IActionResult> DeleteRoleAsync([FromQuery] RoleDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.UserId);
            if (user == null)
                return BadRequest();
            var result = await _userManager.RemoveFromRoleAsync(user, dto.Role);
            if (result.Succeeded)
                return Ok(result);
            return BadRequest();
        }
        [HttpPost("newRole")]
        public async Task<ActionResult>AddNewRole(NewRoleDto  newRoleDto)
        {
            var newRole = new IdentityRole()
            {
                Name = newRoleDto.RoleName,
            };

            var result = await _roleManager.CreateAsync(newRole);
            if (result.Succeeded)
                return Ok(new ApiResponse(200));
            return BadRequest(new ApiResponse(400));
        }




    }
}
