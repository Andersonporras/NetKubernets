using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NetKubernets.Data.Properties;
using NetKubernets.Dtos.PropertieDTO;
using NetKubernets.Middleware;
using NetKubernets.Model;

namespace NetKubernets.Controllers
{

[Route("api/[controller]")]
[ApiController]
public class PropiertieController : ControllerBase{

    private readonly IPropertieRepository _repository;
    private IMapper _mapper;
    
    public PropiertieController(
        IPropertieRepository repository,
        IMapper mapper
    )
    {
        _mapper = mapper;
        _repository = repository;
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<PropertieRepository>>> Getpropierties()
    {
        var propierties =  await _repository.GetAllProperties();
        return Ok(_mapper.Map<IEnumerable<PropertieResponseDTO>>(propierties));
    }


    [HttpGet("{id}", Name = "GetPropertieById")]
    public async Task<ActionResult<PropertieResponseDTO>> GetPropertieById(int id)
    {
        var propiertie =  await _repository.GetPropertieById(id);

        if(propiertie is null)
        {
            throw new MiddlewareExeception(
                HttpStatusCode.NotFound,
                new {mensaje = $"Is no found the propiertie by id {id}"}
            );

        }

        return Ok(_mapper.Map<PropertieResponseDTO>(propiertie));

    }

    [HttpPost]
    public async Task<ActionResult<PropertieResponseDTO>> Createpropiertie( [FromBody] PropertieRequestDTO propiertie)
    {
        var propiertieModel =  _mapper.Map<Propertie>(propiertie);
            await _repository.CreatePropertie(propiertieModel);
            await _repository.SaveChanges();

        var propiertieResponse = _mapper.Map<PropertieResponseDTO>(propiertieModel);

        return CreatedAtRoute(nameof(GetPropertieById), new {propiertieResponse.Id}, propiertieResponse);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Deletepropiertie(int id)
    {
        await _repository.DeletePropertie(id);
        await _repository.SaveChanges();
        return Ok();
    }
}
}