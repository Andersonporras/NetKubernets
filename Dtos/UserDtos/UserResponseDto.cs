using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NetKubernets.Dtos.UserDtos
{
    public class UserReponseDto
    {
        public string? Id {get;set;}
        public string? Name { get; set; }
        public string? Token { get; set; }
        public string? LastName { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
}