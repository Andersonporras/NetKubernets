using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NetKubernets.Models;

namespace NetKubernets.Token
{
    public interface IJwtGenerator
    {
        string CreateToken(User user);
    }
}