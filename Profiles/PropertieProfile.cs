using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NetKubernets.Dtos.PropertieDTO;
using NetKubernets.Model;
using AutoMapper;

namespace NetKubernets.Profiles
{
    public class PropertieProfile : Profile
    {
        public PropertieProfile()
        {
           CreateMap<Propertie, PropertieResponseDTO>();
           CreateMap<PropertieRequestDTO, Propertie>();
        }
    }
}