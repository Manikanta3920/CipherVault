using System.Security.Claims;
using CipherVault.Interfaces.Services;
using Microsoft.AspNetCore.Http;

namespace CipherVault.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int UserId
        {
            get
            {
                var value = _httpContextAccessor.HttpContext?
                    .User
                    .FindFirst(ClaimTypes.NameIdentifier)?
                    .Value;

                return string.IsNullOrEmpty(value) ? 0 : int.Parse(value);
            }
        }
        public string UserName
        {
            get
            {
                return _httpContextAccessor.HttpContext?
                    .User?
                    .Identity?
                    .Name ?? "User";
            }
        }
    }
}