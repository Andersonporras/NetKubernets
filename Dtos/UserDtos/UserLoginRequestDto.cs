using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetKubernets.Dtos.UserDtos
{
    public class UserLoginRequestDto
    {
        public string? Email { get; set; }
        public string? Passsword { get; set; }
    }
}