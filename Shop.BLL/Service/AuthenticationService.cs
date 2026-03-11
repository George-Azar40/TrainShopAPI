using Azure.Core;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Shop.DAL.DTO.Request;
using Shop.DAL.DTO.Response;
using Shop.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Shop.BLL.Service
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;
        public AuthenticationService(UserManager<ApplicationUser> userManager , IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest request)
        {
            var user = request.Adapt<ApplicationUser>();
            var result = await _userManager.CreateAsync(user , request.Password);

            if(!result.Succeeded)
            {
                return new RegisterResponse()
                {
                    Message = string.Join(", ", result.Errors.Select(e => e.Description)),
                    Success = false
                };
            }

            await _userManager.AddToRoleAsync(user, "User");

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            token = HttpUtility.UrlEncode(token);

            var confirmLinkPage = $"https://localhost:7057/api/Account/confirm?token={token}&email={user.Email}";

            await _emailSender.SendEmailAsync(user.Email , "Welcome" , $"<a href={confirmLinkPage}>confirm</a>");
            return new RegisterResponse()
            {
                Message = $"Welcome {user.FullName}",
                Success = true
            };

        }
        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user =await _userManager.FindByEmailAsync(request.Email);

           

            if(user is null)
            {
                return new LoginResponse()
                {
                    Message = "Invalid Email",
                    Success = false
                };
            }
            if (!user.EmailConfirmed)
            {
                return new LoginResponse()
                {
                    Message = "Email not confirmed",
                    Success = false
                };
            }

            var result = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!result)
            {
                await _emailSender.SendEmailAsync(user.Email, "Welcome", "Some One Tries To Signin To Your account");
                return new LoginResponse()
                {
                    Message = "Invalid Password",
                    Success = false
                };
            }

            var token = await _userManager.GenerateUserTokenAsync(user, TokenOptions.DefaultProvider, "login");

            var LoginLinkPage = $"https://localhost:7057/api/Account/confirmlogin?token={token}&email={user.Email}";

            await _emailSender.SendEmailAsync(user.Email, "Confirm Login", $"<a href='{LoginLinkPage}'>confirm</a>");
          

            return new LoginResponse()
            {
                Message = "Welcome",
                Success = true
            };

        }
    }
}
