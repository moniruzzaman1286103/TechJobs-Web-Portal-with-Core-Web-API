using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechJobs.Application.DTOs;
using TechJobs.Models;

namespace TechJobs.Application.Interfaces
{
   public interface IAuthService
   {
      Task<User?> RegisterAsync(UserDto request);
      Task<TokenResponseDto?> LoginAsync(LoginDto request);
      Task<TokenResponseDto?> RefreshTokensAsync(RefreshTokenRequestDto request);

   }
}
