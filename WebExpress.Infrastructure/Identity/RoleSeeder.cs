
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using WebExpress.Domane.Models.Enams;

namespace WebExpress.Infrastructure.Identity
{
    public static class RoleSeeder
    {
        public static async Task SeedRoleAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var roles = Enum.GetNames<Role>();

            foreach (var role in roles)
            {
               if(!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
    }
}
