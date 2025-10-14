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
                new() { Name = AutoTallerRoles.Recepcionista, Description = "Recepcionista del taller", CreatedAt = DateTime.UtcNow },
                new() { Name = "Cliente", Description = "Cliente del taller", CreatedAt = DateTime.UtcNow }
            };
            await context.Rols.AddRangeAsync(roles);
            await context.SaveChangesAsync();
        }

        if (!await context.Usuarios.AnyAsync())
        {
            var roles = await context.Rols.AsNoTracking().ToListAsync();
            var clienteRole = roles.FirstOrDefault(r => r.Name == "Cliente");
            var adminRole = roles.FirstOrDefault(r => r.Name == AutoTallerRoles.Admin);

            var usuarios = new List<Usuario>();

            // Usuarios base
            var adminUser = new Usuario
            {
                Nombre = "Administrador",
                Email = "admin@taller.com",
                RolId = adminRole?.Id ?? clienteRole?.Id ?? 0,
                CreatedAt = DateTime.UtcNow
            };
            adminUser.Password = passwordHasher.HashPassword(adminUser, "Admin123!");
            usuarios.Add(adminUser);

            var pedroUser = new Usuario
            {
                Nombre = "Pedro",
                Email = "pmecanico@taller.com",
                RolId = clienteRole?.Id ?? 0,
                CreatedAt = DateTime.UtcNow
            };
            pedroUser.Password = passwordHasher.HashPassword(pedroUser, "Mecanico123!");
            usuarios.Add(pedroUser);

            var anaUser = new Usuario
            {
                Nombre = "Ana",
                Email = "arecepcion@taller.com",
                RolId = clienteRole?.Id ?? 0,
                CreatedAt = DateTime.UtcNow
            };
            anaUser.Password = passwordHasher.HashPassword(anaUser, "Recepcionista123!");
            usuarios.Add(anaUser);

            var juanUser = new Usuario
            {
                Nombre = "Juan Pérez",
                Email = "mecanico@taller.com",
                RolId = clienteRole?.Id ?? 0,
                CreatedAt = DateTime.UtcNow
            };
            juanUser.Password = passwordHasher.HashPassword(juanUser, "Mecanico123!");
            usuarios.Add(juanUser);

            var carlosUser = new Usuario
            {
                Nombre = "Carlos López",
                Email = "mecanico2@taller.com",
                RolId = clienteRole?.Id ?? 0,
                CreatedAt = DateTime.UtcNow
            };
            carlosUser.Password = passwordHasher.HashPassword(carlosUser, "Mecanico2023!");
            usuarios.Add(carlosUser);

            var mariaUser = new Usuario
            {
                Nombre = "María García",
                Email = "recepcionista@taller.com",
                RolId = clienteRole?.Id ?? 0,
                CreatedAt = DateTime.UtcNow
            };
            mariaUser.Password = passwordHasher.HashPassword(mariaUser, "Recepcionista123!");
            usuarios.Add(mariaUser);

            // Clientes genéricos de prueba
            var cliente1 = new Usuario
            {
                Nombre = "Cliente Genérico 1",
                Email = "cliente1@taller.com",
                RolId = clienteRole?.Id ?? 0,
                CreatedAt = DateTime.UtcNow
            };
            cliente1.Password = passwordHasher.HashPassword(cliente1, "Cliente123!");
            usuarios.Add(cliente1);

            var cliente2 = new Usuario
            {
                Nombre = "Cliente Genérico 2",
                Email = "cliente2@taller.com",
                RolId = clienteRole?.Id ?? 0,
                CreatedAt = DateTime.UtcNow
            };
            cliente2.Password = passwordHasher.HashPassword(cliente2, "Cliente123!");
            usuarios.Add(cliente2);

            var cliente3 = new Usuario
            {
                Nombre = "Cliente Genérico 3",
                Email = "cliente3@taller.com",
                RolId = clienteRole?.Id ?? 0,
                CreatedAt = DateTime.UtcNow
            };
            cliente3.Password = passwordHasher.HashPassword(cliente3, "Cliente123!");
            usuarios.Add(cliente3);

            // Migrar todos los clientes existentes a usuarios
            var clientes = await context.Clientes.AsNoTracking().ToListAsync();
            foreach (var cliente in clientes)
            {
                var usuario = new Usuario
                {
                    Nombre = $"{cliente.Nombre} {cliente.Apellido}",
                    Email = cliente.Email.Value,
                    RolId = clienteRole?.Id ?? 0,
                    CreatedAt = cliente.FechaRegistro
                };
                usuario.Password = passwordHasher.HashPassword(usuario, cliente.Contrasenia ?? "Cliente123!");
                usuarios.Add(usuario);
            }

            await context.Usuarios.AddRangeAsync(usuarios);
            await context.SaveChangesAsync();
        }
    }

    public static async Task SeedInitialDataAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Solo si la base está vacía
        // País, Departamento, Ciudad
        if (!await context.Paises.AnyAsync()) {
            var pais = new Domain.Entities.Pais { NombrePais = "Colombia" };
            await context.Paises.AddAsync(pais);
            await context.SaveChangesAsync();
        }
        if (!await context.Departamentos.AnyAsync()) {
            var pais = await context.Paises.FirstAsync();
            var departamento = new Domain.Entities.Departamento { NombreDepartamento = "Cundinamarca", Pais = pais };
            await context.Departamentos.AddAsync(departamento);
            await context.SaveChangesAsync();
        }
        if (!await context.Ciudades.AnyAsync()) {
            var departamento = await context.Departamentos.FirstAsync();
            var ciudad = new Domain.Entities.Ciudad { NombreCiudad = "Bogotá", Departamento = departamento };
            await context.Ciudades.AddAsync(ciudad);
            await context.SaveChangesAsync();
        }

        // Direcciones y Documentos
        if (!await context.Direcciones.AnyAsync()) {
            var ciudad = await context.Ciudades.FirstAsync();
            var direcciones = new List<Domain.Entities.Direccion>();
            for (int i = 1; i <= 5; i++)
            {
                direcciones.Add(new Domain.Entities.Direccion
                {
                    NumeroDireccion = Domain.ValueObjects.NumeroDireccion.Create($"{i}00"),
                    Description = $"Dirección {i}",
                    Ciudad = ciudad
                });
            }
            await context.Direcciones.AddRangeAsync(direcciones);
            await context.SaveChangesAsync();
        }
        if (!await context.Documentos.AnyAsync()) {
            var documentos = new List<Domain.Entities.Documento>();
            for (int i = 1; i <= 5; i++)
            {
                documentos.Add(new Domain.Entities.Documento
                {
                    Numero = $"1000{i}234",
                    TipoDocumento = Domain.Enums.TipoDocumento.CC
                });
            }
            await context.Documentos.AddRangeAsync(documentos);
            await context.SaveChangesAsync();
        }

        // Crear clientes
        if (!await context.Clientes.AnyAsync()) {
            var direcciones = await context.Direcciones.ToListAsync();
            var documentos = await context.Documentos.ToListAsync();
            var clientes = new List<Domain.Entities.Cliente>();
            for (int i = 1; i <= 5; i++)
            {
                clientes.Add(new Domain.Entities.Cliente
                {
                    Nombre = $"Cliente{i}",
                    Apellido = $"Apellido{i}",
                    Email = new Domain.ValueObjects.Email($"cliente{i}@mail.com"),
                    Telefono = $"30000000{i}",
                    FechaRegistro = DateTime.UtcNow,
                    Direccion = direcciones[i-1],
                    Documento = documentos[i-1],
                    Contrasenia = "Cliente123!"
                });
            }
            await context.Clientes.AddRangeAsync(clientes);
            await context.SaveChangesAsync();
        }

        // Crear vehículos y relaciones ClienteVehiculo
        if (!await context.Vehiculos.AnyAsync()) {
            var vehiculos = new List<Domain.Entities.Vehiculo>();
            for (int i = 1; i <= 5; i++)
            {
                // VIN: 17 caracteres, ejemplo: 1HGCM82633A123456
                // Prefijo 11 + número 6 = 17
                var vinStr = $"1HGCM82633A{i:000000}"; // 11+6=17
                var vehiculo = new Domain.Entities.Vehiculo
                {
                    TipoVehiculo = Domain.Enums.TipoVehiculo.AUTO,
                    Marca = "Toyota",
                    Modelo = $"Corolla {i}",
                    Año = 2015 + i,
                    Vin = new Domain.ValueObjects.Vin(vinStr),
                    Color = "Blanco"
                };
                vehiculos.Add(vehiculo);
            }
            await context.Vehiculos.AddRangeAsync(vehiculos);
            await context.SaveChangesAsync();
        }
        if (!await context.ClienteVehiculos.AnyAsync()) {
            var clientes = await context.Clientes.ToListAsync();
            var vehiculos = await context.Vehiculos.ToListAsync();
            var relaciones = new List<Domain.Entities.ClienteVehiculo>();
            for (int i = 0; i < 5; i++)
            {
                relaciones.Add(new Domain.Entities.ClienteVehiculo
                {
                    Id_Cliente = clientes[i].Id,
                    Id_Vehiculo = vehiculos[i].Id
                });
            }
            await context.ClienteVehiculos.AddRangeAsync(relaciones);
            await context.SaveChangesAsync();
        }

        // Eliminado: ahora todo personal se inserta como usuario

        // Crear repuestos
        if (!await context.Repuestos.AnyAsync()) {
            var repuestos = new List<Domain.Entities.Repuesto>();
            var marcas = new[] { "Toyota", "Chevrolet", "Renault", "Mazda", "Kia" };
            var modelos = new[] { "Corolla", "Spark", "Logan", "3", "Rio" };
            var categorias = new[] { "Filtros", "Frenos", "Motor", "Suspensión", "Eléctrico" };
            for (int i = 1; i <= 5; i++)
            {
                repuestos.Add(new Domain.Entities.Repuesto
                {
                    Nombre = $"Repuesto {i}",
                    CodigoRepuesto = $"REP00{i}",
                    Descripcion = $"Repuesto de prueba {i}",
                    Precio = 10000 * i,
                    StockActual = 10 * i,
                    StockMinimo = 2,
                    Marca = marcas[i-1],
                    Modelo = modelos[i-1],
                    Categoria = categorias[i-1]
                });
            }
            await context.Repuestos.AddRangeAsync(repuestos);
            await context.SaveChangesAsync();
        }

        // Crear órdenes de servicio y detalles
        if (!await context.OrdenServicios.AnyAsync()) {
            var clientes = await context.Clientes.ToListAsync();
            var vehiculos = await context.Vehiculos.ToListAsync();
            var personal = await context.Personales.ToListAsync();
            var ordenes = new List<Domain.Entities.OrdenServicio>();
            for (int i = 0; i < 5; i++)
            {
                var orden = new Domain.Entities.OrdenServicio
                {
                    ClienteId = clientes[i].Id,
                    VehiculoId = vehiculos[i].Id,
                    PersonalId = personal[0].Id,
                    TipoOrdenServicio = Domain.Enums.TipoOrdenServicio.MantenimientoPreventivo,
                    Estado = Domain.Enums.EstadoOrdenServicio.Recibida,
                    Descripcion = $"Mantenimiento preventivo {i+1}",
                    FechaCreacion = DateTime.UtcNow,
                    Observaciones = "Sin observaciones"
                };
                ordenes.Add(orden);
            }
            await context.OrdenServicios.AddRangeAsync(ordenes);
            await context.SaveChangesAsync();
        }
        if (!await context.DetalleOrdenes.AnyAsync()) {
            var ordenes = await context.OrdenServicios.ToListAsync();
            var repuestos = await context.Repuestos.ToListAsync();
            var detalles = new List<Domain.Entities.DetalleOrden>();
            int count = Math.Min(ordenes.Count, repuestos.Count);
            for (int i = 0; i < count; i++)
            {
                detalles.Add(new Domain.Entities.DetalleOrden
                {
                    Id_OrdenServicio = ordenes[i].Id,
                    Id_Repuesto = repuestos[i].Id,
                    Cantidad = 1,
                    Precio = repuestos[i].Precio
                });
            }
            await context.DetalleOrdenes.AddRangeAsync(detalles);
            await context.SaveChangesAsync();
        }

        // Crear facturas
        if (!await context.Facturas.AnyAsync()) {
            var ordenes = await context.OrdenServicios.ToListAsync();
            var detalles = await context.DetalleOrdenes.ToListAsync();
            var facturas = new List<Domain.Entities.Factura>();
            int count = Math.Min(ordenes.Count, detalles.Count);
            for (int i = 0; i < count; i++)
            {
                facturas.Add(new Domain.Entities.Factura
                {
                    OrdenServicioId = ordenes[i].Id,
                    Numero = $"FAC00{i+1}",
                    FechaEmision = DateTime.UtcNow,
                    MontoTotal = detalles[i].Precio,
                    Iva = detalles[i].Precio * 0.19m,
                    Observaciones = "Factura de prueba"
                });
            }
            await context.Facturas.AddRangeAsync(facturas);
            await context.SaveChangesAsync();
        }

        // Auditoría ejemplo
        if (!await context.Auditorias.AnyAsync()) {
            var personal = await context.Personales.FirstOrDefaultAsync();
            await context.Auditorias.AddAsync(new Domain.Entities.Auditoria
            {
                EntidadAfectada = "Cliente",
                TipoAccion = Domain.Enums.TipoAccion.Crear,
                Id_Personal = personal?.Id,
                MarcaTiempo = DateTime.UtcNow,
                Detalle = "Creación de cliente de prueba"
            });
            await context.SaveChangesAsync();
        }

        // Migrar todos los clientes existentes a usuarios (si no existen ya)
        // Asegurar que el rol Cliente existe y obtener su Id
        var clienteRole = await context.Rols.FirstOrDefaultAsync(r => r.Name == "Cliente");
        if (clienteRole == null)
        {
            clienteRole = new Domain.Entities.Auth.Rol
            {
                Name = "Cliente",
                Description = "Cliente del taller",
                CreatedAt = DateTime.UtcNow
            };
            await context.Rols.AddAsync(clienteRole);
            await context.SaveChangesAsync();
        }
        var clienteRoleId = clienteRole.Id;
        var passwordHasher = serviceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.IPasswordHasher<Domain.Entities.Auth.Usuario>>();
        var usuariosEmails = await context.Usuarios.Select(u => u.Email).ToListAsync();
        var clientesParaMigrar = await context.Clientes.AsNoTracking().ToListAsync();
        var nuevosUsuarios = new List<Domain.Entities.Auth.Usuario>();
        foreach (var cliente in clientesParaMigrar)
        {
            if (!usuariosEmails.Contains(cliente.Email.Value))
            {
                var usuario = new Domain.Entities.Auth.Usuario
                {
                    Nombre = $"{cliente.Nombre} {cliente.Apellido}",
                    Email = cliente.Email.Value,
                    RolId = clienteRoleId,
                    CreatedAt = cliente.FechaRegistro
                };
                usuario.Password = passwordHasher.HashPassword(usuario, cliente.Contrasenia ?? "Cliente123!");
                nuevosUsuarios.Add(usuario);
            }
        }
        if (nuevosUsuarios.Count > 0)
        {
            await context.Usuarios.AddRangeAsync(nuevosUsuarios);
            await context.SaveChangesAsync();
        }
    }
}