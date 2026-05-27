using Microsoft.AspNetCore.Identity;
using NetKubernets.Model;
using NetKubernets.Models;

namespace NetKubernets.Data;

public class LoadDatabase
{
    public static async Task InsertData(AppDbContext context, UserManager<User> userManager)
    {
        if (!userManager.Users.Any())
        {
            var user = new User
            { 
                Name = "Ander",
                LastName = "Porras",
                Email = "anderson.porras@gmail.com",
                UserName = "Ander.Porras",
                PhNumber = "123456"               
            };
           await userManager.CreateAsync(user,"*Ander8769*");
        }
    
        if (!context.Properties!.Any())
        {
           context.Properties!.AddRange(
            new Propertie
            {
                Name=" Casa de playa",
                Address ="avenida poblado",
                price = 4500M,
                DateCreation = DateTime.Now,

            },
             new Propertie
            {
                Name=" Casa de invierno",
                Address ="avenida la Roca",
                price = 3500M,
                DateCreation = DateTime.Now,
                
            }
           );   
        }

        context.SaveChanges();
    }
}

