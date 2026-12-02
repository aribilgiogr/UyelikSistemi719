using Core.Concretes.DTOs.Auth;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace Core.Abstracts.IServices
{
    public interface IAuthService
    {
        Task<SignInResult> LoginAsync(LoginDto dto);
        Task<IdentityResult> RegisterAsync(RegisterDto dto);
        Task<ProfileDto?> GetProfileAsync(ClaimsPrincipal user);
    }
}
