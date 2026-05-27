using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NetKubernets.Dtos.PropertieDTO
{
    public class PropertieRequestDTO
    {
    public string? Name { get; set; }

    public string? Address { get; set; }

    public decimal Price { get; set; }

    public string? Picture { get; set; }

    }
}