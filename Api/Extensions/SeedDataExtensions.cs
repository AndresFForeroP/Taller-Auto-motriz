using Domain.Entities.Auth;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Api.Helpers;

namespace Api.Extensions;

public static class SeedDataExtensions
{
    public static async Task SeedRolesAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();


        if (!await context.Rols.AnyAsync())
        {
            var roles = new List<Rol>
            {
                new() { Name = AutoTallerRoles.Admin, Description = "Administrador del taller", CreatedAt = DateTime.UtcNow },
                new() { Name = AutoTallerRoles.Mecanico, Description = "Mecánico del taller", CreatedAt = DateTime.UtcNow },
                new() { Name = AutoTallerRoles.Recepcionista, Description = "Recepcionista del taller", CreatedAt = DateTime.UtcNow }
            };

            await context.Rols.AddRangeAsync(roles);
            await context.SaveChangesAsync();
        }


        if (!await context.Usuarios.AnyAsync())
        {
            var roles = await context.Rols.AsNoTracking().ToListAsync();
            var adminRole = roles.First(r => r.Name == AutoTallerRoles.Admin);
            var mecanicoRole = roles.First(r => r.Name == AutoTallerRoles.Mecanico);
            var recepcionistaRole = roles.First(r => r.Name == AutoTallerRoles.Recepcionista);

            var adminUser = new Usuario
            {
                Nombre = "Administrador",
                Email = "admin@taller.com",
                RolId = adminRole.Id,
                CreatedAt = DateTime.UtcNow
            };
            adminUser.Password = passwordHasher.HashPassword(adminUser, "Admin123!");
        
            var mecanicoUser = new Usuario
            {
                Nombre = "Juan Pérez",
                Email = "mecanico@taller.com",
                RolId = mecanicoRole.Id,
                CreatedAt = DateTime.UtcNow
            };
            mecanicoUser.Password = passwordHasher.HashPassword(mecanicoUser, "Mecanico123!");
            
            var mecanico2User = new Usuario
            {
                Nombre = "Carlos López",
                Email = "mecanico2@taller.com",
                RolId = mecanicoRole.Id,
                CreatedAt = DateTime.UtcNow
            };
            mecanico2User.Password = passwordHasher.HashPassword(mecanico2User, "Mecanico2023!");
            
            var recepcionistaUser = new Usuario
            {
                Nombre = "María García",
                Email = "recepcionista@taller.com",
                RolId = recepcionistaRole.Id,
                CreatedAt = DateTime.UtcNow
            };
            recepcionistaUser.Password = passwordHasher.HashPassword(recepcionistaUser, "Recepcionista123!");

            await context.Usuarios.AddRangeAsync(
                adminUser, mecanicoUser, mecanico2User, recepcionistaUser
            );
            await context.SaveChangesAsync();
        }
    }
}