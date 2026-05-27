using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NetKubernets.Model;

namespace NetKubernets.Data.Properties
{

    public interface IPropertieRepository
    {
        Task <bool> SaveChanges();

        Task<IEnumerable<Propertie>> GetAllProperties();

        Task<Propertie> GetPropertieById(int Id);

        Task CreatePropertie(Propertie propertie);

        Task DeletePropertie(int id);
    }
    
}