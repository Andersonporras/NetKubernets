using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using NetKubernets.Middleware;
using NetKubernets.Model;
using NetKubernets.Models;
using NetKubernets.Token;

namespace NetKubernets.Data.Properties
{
    public class PropertieRepository : IPropertieRepository
    {
        private readonly AppDbContext _context;
        private readonly IUserSesion _userSesion;
        private readonly UserManager<User> _userManager;

        public PropertieRepository(AppDbContext context,IUserSesion sesion,UserManager<User> userManager)
        {
            _context = context;
            _userSesion = sesion;
            _userManager = userManager;
        }

        public async Task CreatePropertie(Propertie propertie)
        {
            var user = await _userManager.FindByNameAsync(_userSesion.GetUserSesion());
            if (user is null)
            {
                throw new MiddlewareExeception(
                    HttpStatusCode.Unauthorized,
                    new {mensaje = "The user does not valid for this operation"}
                );
            }
            if (propertie is null)
            {
                    throw new MiddlewareExeception(
                    HttpStatusCode.BadRequest,
                    new {mensaje = "The propertie'data doesn't correct"}
                );
            }

            propertie.DateCreation = DateTime.Now;
            propertie.UserId = Guid.Parse(user!.Id);

          await  _context.Properties!.AddAsync(propertie);
        }

        public async Task DeletePropertie(int id)
        {
            var propertie = await _context.Properties!.FirstOrDefaultAsync(x=> x.Id == id);
            _context.Properties!.Remove(propertie!);
        }

        public async Task<IEnumerable<Propertie>> GetAllProperties()
        {
            return await _context.Properties!.ToListAsync();
        }

        public async Task<Propertie> GetPropertieById(int Id)
        {
            return await _context.Properties!.FirstOrDefaultAsync(x => x.Id == Id)!;                        
        }

        public async Task<bool> SaveChanges()
        {
            return ( (await _context.SaveChangesAsync()) >= 0) ;
        }
    }
}