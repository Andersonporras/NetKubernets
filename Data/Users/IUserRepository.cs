using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NetKubernets.Dtos.UserDtos;

namespace NetKubernets.Data.Users
{
    public interface IUserRepository
    {
        Task<UserReponseDto> GetUser();

        Task<UserReponseDto> Login(UserLoginRequestDto request);

        Task<UserReponseDto> RegisterUser(UserRegisterRequestDto request);
    }
}