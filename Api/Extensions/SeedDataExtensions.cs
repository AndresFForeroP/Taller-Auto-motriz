using Domain.Entities.Auth;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Api.Extensions;

public static class SeedDataExtensions
{
    public static async Task SeedRolesAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<UserMember>>();

        // Crear roles de prueba si no existen
        if (!await context.Rols.AnyAsync())
        {
            var roles = new List<Rol>
            {
                new() { Name = "Admin", Description = "Administrador del taller", CreatedAt = DateTime.UtcNow },
                new() { Name = "Mecanico", Description = "Mecánico del taller", CreatedAt = DateTime.UtcNow },
                new() { Name = "Recepcionista", Description = "Recepcionista del taller", CreatedAt = DateTime.UtcNow },
                new() { Name = "usuario", Description = "Usuario estándar", CreatedAt = DateTime.UtcNow }
            };

            await context.Rols.AddRangeAsync(roles);
            await context.SaveChangesAsync();
        }

        // Crear usuarios de prueba si no existen
        if (!await context.UsersMembers.AnyAsync())
        {
            // Obtener roles sin tracking para evitar conflictos
            var roles = await context.Rols.AsNoTracking().ToListAsync();
            var adminRole = roles.First(r => r.Name == "Admin");
            var mecanicoRole = roles.First(r => r.Name == "Mecanico");
            var recepcionistaRole = roles.First(r => r.Name == "Recepcionista");
            var usuarioRole = roles.First(r => r.Name == "usuario");

            // Usuario Admin
            var adminUser = new UserMember
            {
                Username = "admin",
                Email = "admin@taller.com",
                CreatedAt = DateTime.UtcNow
            };
            adminUser.Password = passwordHasher.HashPassword(adminUser, "Admin123!");
            
            // Usuario Mecánico 1
            var mecanicoUser = new UserMember
            {
                Username = "mecanico1",
                Email = "mecanico@taller.com",
                CreatedAt = DateTime.UtcNow
            };
            mecanicoUser.Password = passwordHasher.HashPassword(mecanicoUser, "Mecanico123!");
            
            // Usuario Mecánico 2
            var mecanico2User = new UserMember
            {
                Username = "mecanico2",
                Email = "mecanico2@taller.com",
                CreatedAt = DateTime.UtcNow
            };
            mecanico2User.Password = passwordHasher.HashPassword(mecanico2User, "Mecanico2023!");
            
            // Usuario Recepcionista
            var recepcionistaUser = new UserMember
            {
                Username = "recepcionista",
                Email = "recepcionista@taller.com",
                CreatedAt = DateTime.UtcNow
            };
            recepcionistaUser.Password = passwordHasher.HashPassword(recepcionistaUser, "Recepcionista123!");
            
            // Usuario regular 1
            var cliente1User = new UserMember
            {
                Username = "cliente1",
                Email = "cliente1@email.com",
                CreatedAt = DateTime.UtcNow
            };
            cliente1User.Password = passwordHasher.HashPassword(cliente1User, "Cliente123!");
            
            // Usuario regular 2
            var cliente2User = new UserMember
            {
                Username = "cliente2",
                Email = "cliente2@email.com",
                CreatedAt = DateTime.UtcNow
            };
            cliente2User.Password = passwordHasher.HashPassword(cliente2User, "Cliente2023!");

            // Agregar usuarios a la base de datos
            await context.UsersMembers.AddRangeAsync(
                adminUser, mecanicoUser, mecanico2User, 
                recepcionistaUser, cliente1User, cliente2User
            );
            await context.SaveChangesAsync();
            
            // Asignar roles después de que los usuarios estén guardados
            var trackedRoles = await context.Rols.ToListAsync();
            var trackedUsers = await context.UsersMembers.ToListAsync();
            
            // Crear relaciones UserMemberRol explícitamente
            var userMemberRols = new List<UserMemberRol>();
            
            foreach (var user in trackedUsers)
            {
                var roleToAssign = user.Username switch
                {
                    "admin" => trackedRoles.First(r => r.Name == "Admin"),
                    "mecanico1" or "mecanico2" => trackedRoles.First(r => r.Name == "Mecanico"),
                    "recepcionista" => trackedRoles.First(r => r.Name == "Recepcionista"),
                    _ => trackedRoles.First(r => r.Name == "usuario")
                };
                
                userMemberRols.Add(new UserMemberRol
                {
                    UserMemberId = user.Id,
                    RolId = roleToAssign.Id
                });
            }
            
            await context.UserMemberRols.AddRangeAsync(userMemberRols);
            await context.SaveChangesAsync();
        }
    }
}