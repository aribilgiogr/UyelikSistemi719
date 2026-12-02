using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Auth;
using Core.Concretes.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<Member> userManager;
        private readonly SignInManager<Member> signInManager;

        public AuthService(UserManager<Member> userManager, SignInManager<Member> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        public async Task<ProfileDto?> GetProfileAsync(ClaimsPrincipal user)
        {
            if(signInManager.IsSignedIn(user))
            {
                var member = await userManager.GetUserAsync(user);
                if (member != null)
                {
                    var roles = await userManager.GetRolesAsync(member);
                    return new ProfileDto
                    {
                        Id = member.Id,
                        UserName = member.UserName!,
                        Email = member.Email!,
                        FullName = $"{member.FirstName} {member.LastName}".Trim(),
                        Role = roles.FirstOrDefault() ?? string.Empty
                    };
                }
            }
            return null;
        }

        public async Task<SignInResult> LoginAsync(LoginDto dto)
        {
            return await signInManager.PasswordSignInAsync(dto.UserName, dto.Password, dto.RememberMe, false);
        }

        public async Task<IdentityResult> RegisterAsync(RegisterDto dto)
        {
            var member = new Member
            {
                UserName = dto.UserName,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
            };

            var response = await userManager.CreateAsync(member, dto.Password);

            if (response.Succeeded)
            {
                await userManager.AddToRoleAsync(member, "User");
            }

            return response;
        }
    }
}
