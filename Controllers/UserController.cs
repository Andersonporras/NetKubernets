using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetKubernets.Data.Users;
using NetKubernets.Dtos.UserDtos;
using NetKubernets.Models;

namespace NetKubernets.Controllers
{
    
[Route("api/[controller]")]
[ApiController]
public class UsuarioController : ControllerBase {

    private readonly IUserRepository _repository;

    public UsuarioController(IUserRepository repository)
    {
        _repository = repository;
    }
  
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<UserReponseDto>> Login(
        [FromBody] UserLoginRequestDto request)
    {
        
        return await _repository.Login(request);
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<UserReponseDto>> register(
        [FromBody] UserRegisterRequestDto request)
    {
        
        return await _repository.RegisterUser(request);

    }
   
    [HttpGet]
    public async Task<ActionResult<UserReponseDto>> ReturnUser()
    {      
        return await _repository.GetUser();
    }

  }
}
