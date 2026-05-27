using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace NetKubernets.Token
{
    public class UserSesion : IUserSesion
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserSesion(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetUserSesion()
        {
            var userName= _httpContextAccessor.HttpContext!.User?.Claims?
                                .FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;

            return userName!;                                
        }
    }
}