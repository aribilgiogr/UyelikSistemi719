using Business.Services;
using Core.Abstracts.IServices;
using Core.Concretes.Entities;
using Data.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Business.Middlewares
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<UyelikContext>(options => options.UseSqlite(configuration.GetConnectionString("uyelik")));

            services.AddIdentity<Member, MemberRole>()
                    .AddEntityFrameworkStores<UyelikContext>()
                    .AddDefaultTokenProviders();

            services.AddScoped<IAuthService, AuthService>();

            return services;
        }

        public static async Task SeedRolesAsync(this IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<MemberRole>>();
            string[] roles = ["Admin", "User", "Moderator"];
            foreach (string role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new MemberRole { Name = role });
                }
            }
        }
    }
}
