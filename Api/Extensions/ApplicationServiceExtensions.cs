using System;
using System.Text;
using System.Threading.RateLimiting;
using Api.Helpers;
using Api.Helpers.Errors;
using Api.Services;
using Application.Abstractions;
using Application.Abstractions.Auth;
using Domain.Entities.Auth;
using FluentValidation;
using Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using AspNetCoreRateLimit;

namespace Api.Extensions;

public static class ApplicationServiceExtensions
{

    public static void ConfigureCors(this IServiceCollection services) =>

        services.AddCors(options =>
        {
            // Política para desarrollo - más permisiva
            options.AddPolicy("CorsPolicy", builder =>
                builder.AllowAnyOrigin()   // Permite cualquier origen en desarrollo
                .AllowAnyMethod()          // Permite GET, POST, PUT, DELETE, etc.
                .AllowAnyHeader());        // Permite cualquier header

            // Política específica para frontend en desarrollo
            options.AddPolicy("FrontendDev", builder =>
                builder.WithOrigins(
                    "http://localhost:3000",  // React/Next.js
                    "http://localhost:4200",  // Angular
                    "http://localhost:5173",  // Vite
                    "http://localhost:8080",  // Vue.js
                    "http://127.0.0.1:3000",
                    "http://127.0.0.1:4200",
                    "http://127.0.0.1:5173",
                    "http://127.0.0.1:8080"
                )
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials());     // Permite cookies/autenticación

            // Política para producción (más restrictiva)
            options.AddPolicy("Production", builder =>
                builder.WithOrigins("https://tu-dominio.com")
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials());
        });
    public static void AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
        services.AddScoped<IUserService, UserService>();
        
        // Servicios de Autenticación
        services.AddScoped<IUsuarioService, Infrastructure.Services.Auth.UsuarioService>();
        services.AddScoped<IRolService, Infrastructure.Services.Auth.RolService>();
        
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        
        // Repositorios
        services.AddScoped<IClienteRepository, Infrastructure.Persistence.Repositories.ClienteRepository>();
        services.AddScoped<IVehiculoRepository, Infrastructure.Persistence.Repositories.VehiculoRepository>();
        services.AddScoped<IOrdenServicioRepository, Infrastructure.Persistence.Repositories.OrdenServicioRepository>();
        services.AddScoped<IRepuestoRepository, Infrastructure.Persistence.Repositories.RepuestoRepository>();
        services.AddScoped<IPersonalRepository, Infrastructure.Persistence.Repositories.PersonalRepository>();
        services.AddScoped<IFacturaRepository, Infrastructure.Persistence.Repositories.FacturaRepository>();
        services.AddScoped<IPaisRepository, Infrastructure.Persistence.Repositories.PaisRepository>();
        services.AddScoped<IDepartamentoRepository, Infrastructure.Persistence.Repositories.DepartamentoRepository>();
        services.AddScoped<ICiudadRepository, Infrastructure.Persistence.Repositories.CiudadRepository>();
        services.AddScoped<IDireccionRepository, Infrastructure.Persistence.Repositories.DireccionRepository>();
        services.AddScoped<IDetalleOrdenRepository, Infrastructure.Persistence.Repositories.DetalleOrdenRepository>();
        services.AddScoped<IAuditoriaRepository, Infrastructure.Persistence.Repositories.AuditoriaRepository>();
        services.AddScoped<IDocumentoRepository, Infrastructure.Persistence.Repositories.DocumentoRepository>();
        services.AddScoped<IEspecificacionesVehiculoRepository, Infrastructure.Persistence.Repositories.EspecificacionesVehiculoRepository>();
        services.AddScoped<IClienteVehiculoRepository, Infrastructure.Persistence.Repositories.ClienteVehiculoRepository>();
        
        // MediatR y Validaciones
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Application.AssemblyReference).Assembly));
        services.AddValidatorsFromAssembly(typeof(Application.AssemblyReference).Assembly);
        services.AddAutoMapper(typeof(Program).Assembly);
     
    }
    public static IServiceCollection AddCustomRateLimiter(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.OnRejected = async (context, token) =>
            {
                var ip = context.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "desconocida";
                context.HttpContext.Response.StatusCode = 429;
                context.HttpContext.Response.ContentType = "application/json";
                var mensaje = $"{{\"message\": \"Demasiadas peticiones desde la IP {ip}. Intenta más tarde.\"}}";
                await context.HttpContext.Response.WriteAsync(mensaje, token);
            };

            // Rate Limiting global por IP
            options.AddPolicy("ipLimiter", httpContext =>
            {
                var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                return RateLimitPartition.GetFixedWindowLimiter(ip, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 100,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                });
            });

            options.AddPolicy("ordenesServicio", httpContext =>
            {
                var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                return RateLimitPartition.GetFixedWindowLimiter($"ordenes-{ip}", _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 60,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 5,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                });
            });

            options.AddPolicy("repuestos", httpContext =>
            {
                var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                return RateLimitPartition.GetFixedWindowLimiter($"repuestos-{ip}", _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 30,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 3,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                });
            });
            // Fixed Window Limiter
            // options.AddFixedWindowLimiter("fixed", opt =>
            // {
            //     opt.Window = TimeSpan.FromSeconds(10);
            //     opt.PermitLimit = 5;
            //     opt.QueueLimit = 0;
            //     opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            // });

            // Sliding Window Limiter
            // options.AddSlidingWindowLimiter("sliding", opt =>
            // {
            //     opt.Window = TimeSpan.FromSeconds(10);
            //     opt.SegmentsPerWindow = 3;
            //     opt.PermitLimit = 6;
            //     opt.QueueLimit = 0;
            //     opt.QueueProcessingOrder = QueueProcessingOrder.NewestFirst;
            //     // Aquí se personaliza la respuesta cuando se excede el límite
            // });

            // Token Bucket Limiter
            // options.AddTokenBucketLimiter("token", opt =>
            // {
            //     opt.TokenLimit = 20;
            //     opt.TokensPerPeriod = 4;
            //     opt.ReplenishmentPeriod = TimeSpan.FromSeconds(10);
            //     opt.QueueLimit = 2;
            //     opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            //     opt.AutoReplenishment = true;
            // });

        });

        return services;
    }
    public static void AddJwt(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JWT>(configuration.GetSection("JWT"));
        _ = services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
            .AddJwtBearer(o =>
            {
                o.RequireHttpsMetadata = false;
                o.SaveToken = false;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    ValidIssuer = configuration["JWT:Issuer"],
                    ValidAudience = configuration["JWT:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Key"]!))
                };
            });
        services.AddAuthorization(options =>
        {

            options.AddPolicy(AutoTallerPolicies.AdminOnly, policy =>
                policy.RequireRole(AutoTallerRoles.Admin));

            options.AddPolicy(AutoTallerPolicies.CanManageUsers, policy =>
                policy.RequireRole(AutoTallerRoles.Admin));

            options.AddPolicy(AutoTallerPolicies.StaffOnly, policy =>
                policy.RequireRole(AutoTallerRoles.Admin, AutoTallerRoles.Mecanico, AutoTallerRoles.Recepcionista));

            options.AddPolicy(AutoTallerPolicies.CanManageInventory, policy =>
                policy.RequireRole(AutoTallerRoles.Admin));

            options.AddPolicy(AutoTallerPolicies.CanViewInventory, policy =>
                policy.RequireRole(AutoTallerRoles.Admin, AutoTallerRoles.Mecanico));

            options.AddPolicy(AutoTallerPolicies.CanCreateOrders, policy =>
                policy.RequireRole(AutoTallerRoles.Admin, AutoTallerRoles.Recepcionista));

            options.AddPolicy(AutoTallerPolicies.CanUpdateOrders, policy =>
                policy.RequireRole(AutoTallerRoles.Admin, AutoTallerRoles.Mecanico));

            options.AddPolicy(AutoTallerPolicies.CanViewOrders, policy =>
                policy.RequireRole(AutoTallerRoles.Admin, AutoTallerRoles.Mecanico, AutoTallerRoles.Recepcionista));

            options.AddPolicy(AutoTallerPolicies.CanManageClients, policy =>
                policy.RequireRole(AutoTallerRoles.Admin, AutoTallerRoles.Recepcionista));

            options.AddPolicy(AutoTallerPolicies.CanViewClients, policy =>
                policy.RequireRole(AutoTallerRoles.Admin, AutoTallerRoles.Mecanico, AutoTallerRoles.Recepcionista));

            options.AddPolicy(AutoTallerPolicies.CanGenerateInvoices, policy =>
                policy.RequireRole(AutoTallerRoles.Admin, AutoTallerRoles.Mecanico));

            options.AddPolicy(AutoTallerPolicies.CanViewInvoices, policy =>
                policy.RequireRole(AutoTallerRoles.Admin, AutoTallerRoles.Mecanico, AutoTallerRoles.Recepcionista));

            options.AddPolicy(AutoTallerPolicies.CanViewReports, policy =>
                policy.RequireRole(AutoTallerRoles.Admin));
        });
    }
    public static void AddValidationErrors(this IServiceCollection services)
    {
        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = actionContext =>
            {

                var errors = actionContext.ModelState.Where(u => u.Value!.Errors.Count > 0)
                                                .SelectMany(u => u.Value!.Errors)
                                                .Select(u => u.ErrorMessage).ToArray();

                var errorResponse = new ApiValidation()
                {
                    Errors = errors
                };

                return new BadRequestObjectResult(errorResponse);
            };
        });
    }
}

