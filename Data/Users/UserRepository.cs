using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NetKubernets.Dtos.UserDtos;
using NetKubernets.Middleware;
using NetKubernets.Models;
using NetKubernets.Token;

namespace NetKubernets.Data.Users
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _singInManager;
        private readonly IJwtGenerator _jwtGenerator;
        private readonly AppDbContext _context;
        private readonly IUserSesion _userSesion;

        public UserRepository(UserManager<User> userManager,SignInManager<User> signInManager,IJwtGenerator jwtGenerator,AppDbContext context,IUserSesion userSesion )
        {
            _userManager = userManager;
            _singInManager = signInManager;
            _jwtGenerator = jwtGenerator;
            _context = context;
            _userSesion = userSesion;
        }
        private UserReponseDto TransformUserToUserDto(User user)
        {
            return new UserReponseDto
            {
                Id =user.Id,
                Name = user.Name,
                LastName = user.LastName,
                Phone = user.PhNumber,
                Email =user.Email,
                UserName = user.UserName,
                Token = _jwtGenerator.CreateToken(user)
            };
        }

        public async Task<UserReponseDto> GetUser()
        {
            var user = await _userManager.FindByNameAsync(_userSesion.GetUserSesion());
            if (user is null)
            {
                throw new MiddlewareExeception(HttpStatusCode.Unauthorized, 
                new {mensaje = "The Token User doesn't exists in the database"});
            }
            return TransformUserToUserDto(user!);   
        }

        public async Task<UserReponseDto> Login(UserLoginRequestDto request)
        {
           var user = await _userManager.FindByEmailAsync(request.Email!);
           if (user is null)
            {
                throw new MiddlewareExeception(HttpStatusCode.Unauthorized, 
                new {mensaje = "The email user doesn't exist in database"});
            }

          var result = await _singInManager.CheckPasswordSignInAsync(user!,request.Passsword!,false);
          if (result.Succeeded)
          {
             return TransformUserToUserDto(user);   
          }
           throw new MiddlewareExeception(HttpStatusCode.Unauthorized,new {mensaje = "the password is incorrect"});
        }

        public async Task<UserReponseDto> RegisterUser(UserRegisterRequestDto request)
        {
           var existEmail = await _context.Users.Where(x => x.Email == request.Email).AnyAsync();
           if (existEmail)
            {
                 throw new MiddlewareExeception(HttpStatusCode.BadRequest,new {mensaje = "the email'user already exists"});
            }

            var ExistUserName = await _context.Users.Where(x => x.UserName == request.UserName).AnyAsync();
           if (ExistUserName)
            {
                 throw new MiddlewareExeception(HttpStatusCode.BadRequest,new {mensaje = "the email'user already exists"});
            }

           var user = new User
           {
               Name = request.Name,
               LastName = request.LastName,
               PhoneNumber = request.phone,
               Email = request.Email,
               UserName = request.UserName
           };

          var resultoperation = await _userManager.CreateAsync(user!,request.Password!);
          if (resultoperation.Succeeded)
            {
                return TransformUserToUserDto(user);
            }

           throw new Exception("is no possible to register user");
        }
    }

}