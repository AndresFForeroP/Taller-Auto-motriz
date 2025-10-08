using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Api.DTOs.Auth;
using Api.Helpers;
using Application.Abstractions;
using Domain.Entities.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Api.Services;

public class UserService : IUserService
{
    private readonly JWT _jwt;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    
    public UserService(IOptions<JWT> jwt, IUnitOfWork unitOfWork, IPasswordHasher<Usuario> passwordHasher)
    {
        _jwt = jwt.Value;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }
    public async Task<string> RegisterAsync(RegisterDto registerDto)
    {
        var usuario = new Usuario
        {
            Nombre = registerDto.Nombre ?? throw new ArgumentNullException(nameof(registerDto.Nombre)),
            Email = registerDto.Email ?? throw new ArgumentNullException(nameof(registerDto.Email)),
            Password = registerDto.Password ?? throw new ArgumentNullException(nameof(registerDto.Password)),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            RefreshTokens = new List<RefreshToken>()
        };

        usuario.Password = _passwordHasher.HashPassword(usuario, registerDto.Password!);

        var usuarioExiste = _unitOfWork.Usuarios
                                    .Find(u => u.Email!.ToLower() == registerDto.Email!.ToLower())
                                    .FirstOrDefault();

        if (usuarioExiste == null)
        {
            var rolPredeterminado = _unitOfWork.Roles
                                    .Find(r => r.Name == AutoTallerRoles.Recepcionista)
                                    .FirstOrDefault();
            
            if (rolPredeterminado == null)
            {
                return "Error: Rol por defecto no encontrado. Contacte al administrador.";
            }
            
            try
            {
               
                usuario.RolId = rolPredeterminado.Id;
                
          
                await _unitOfWork.Usuarios.AddAsync(usuario);
                await _unitOfWork.SaveAsync();

                return $"El usuario {registerDto.Nombre} ha sido registrado exitosamente con el rol por defecto.";
            }
            catch (Exception ex)
            {
                var message = ex.Message;
                return $"Error: {message}";
            }
        }
        else
        {
            return $"El usuario con email {registerDto.Email} ya se encuentra registrado.";
        }
    }
    public async Task<DataUserDto> GetTokenAsync(LoginDto model)
    {
        DataUserDto datosUsuarioDto = new DataUserDto();
        if (string.IsNullOrEmpty(model.Email))
        {
            datosUsuarioDto.IsAuthenticated = false;
            datosUsuarioDto.Message = "El email no puede ser nulo o vacío.";
            return datosUsuarioDto;
        }
        var usuario = await _unitOfWork.Usuarios
                    .GetByEmailAsync(model.Email);

        if (usuario == null)
        {
            datosUsuarioDto.IsAuthenticated = false;
            datosUsuarioDto.Message = $"No existe ningún usuario con el email {model.Email}.";
            return datosUsuarioDto;
        }

        if (string.IsNullOrEmpty(model.Password))
        {
            datosUsuarioDto.IsAuthenticated = false;
            datosUsuarioDto.Message = $"La contraseña no puede ser nula o vacía para el usuario {usuario.Nombre}.";
            return datosUsuarioDto;
        }

        var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.Password!, model.Password);

        if (resultado == PasswordVerificationResult.Success)
        {
            datosUsuarioDto.IsAuthenticated = true;
            JwtSecurityToken jwtSecurityToken = CreateJwtToken(usuario);
            datosUsuarioDto.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            datosUsuarioDto.Email = usuario.Email;
            datosUsuarioDto.Nombre = usuario.Nombre;
            datosUsuarioDto.Rol = usuario.Rol?.Name;

            if (usuario.RefreshTokens.Any(a => a.IsActive))
            {
                var activeRefreshToken = usuario.RefreshTokens.Where(a => a.IsActive == true).FirstOrDefault();
                if (activeRefreshToken != null)
                {
                    datosUsuarioDto.RefreshToken = activeRefreshToken.Token;
                    datosUsuarioDto.RefreshTokenExpires = activeRefreshToken.Expires;
                }
                else
                {
                    // If no active refresh token is found, create a new one
                    var refreshToken = CreateRefreshToken();
                    datosUsuarioDto.RefreshToken = refreshToken.Token;
                    datosUsuarioDto.RefreshTokenExpires = refreshToken.Expires;
                    usuario.RefreshTokens.Add(refreshToken);
                    await _unitOfWork.Usuarios.UpdateAsync(usuario);
                    await _unitOfWork.SaveAsync();
                }
            }
            else
            {
                var refreshToken = CreateRefreshToken();
                datosUsuarioDto.RefreshToken = refreshToken.Token;
                datosUsuarioDto.RefreshTokenExpires = refreshToken.Expires;
                usuario.RefreshTokens.Add(refreshToken);
                await _unitOfWork.Usuarios.UpdateAsync(usuario);
                await _unitOfWork.SaveAsync();
            }

            return datosUsuarioDto;
        }
        datosUsuarioDto.IsAuthenticated = false;
        datosUsuarioDto.Message = $"Credenciales incorrectas para el usuario {usuario.Nombre}.";
        return datosUsuarioDto;
    }

    private JwtSecurityToken CreateJwtToken(Usuario usuario)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Nombre!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Email, usuario.Email!),
            new Claim("uid", usuario.Id.ToString()),
            new Claim("role", usuario.Rol?.Name ?? ""),

        };
        if (string.IsNullOrEmpty(_jwt.Key))
        {
            throw new InvalidOperationException("JWT llave no puede ser nula o vacia");
        }
        var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);
        var jwtSecurityToken = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwt.DurationInMinutes),
            signingCredentials: signingCredentials);
        return jwtSecurityToken;

    }

    private RefreshToken CreateRefreshToken()
    {
        var randomNumber = new byte[32];
        using (var generator = RandomNumberGenerator.Create())
        {
            generator.GetBytes(randomNumber);
            return new RefreshToken
            {
                Token = Convert.ToBase64String(randomNumber),
                Expires = DateTime.UtcNow.AddDays(10),
                Created = DateTime.UtcNow
            };
        }
    }
    public async Task<string> AddRoleAsync(AddRoleDto model)
    {
        if (string.IsNullOrEmpty(model.Email))
        {
            return "Email cannot be null or empty.";
        }
        
        var user = await _unitOfWork.Usuarios.GetByEmailAsync(model.Email);
        if (user == null)
        {
            return $"User with email {model.Email} does not exist.";
        }

        var rolExists = _unitOfWork.Roles
                                    .Find(r => r.Name!.Equals(model.RoleName, StringComparison.CurrentCultureIgnoreCase))
                                    .FirstOrDefault();

        if (rolExists != null)
        {
            user.RolId = rolExists.Id;
            await _unitOfWork.Usuarios.UpdateAsync(user);
            await _unitOfWork.SaveAsync();

            return $"Role {model.RoleName} added to user {user.Nombre} successfully.";
        }

        return $"Role {model.RoleName} was not found.";
    }
    public async Task<DataUserDto> RefreshTokenAsync(string refreshToken)
    {
        var dataUserDto = new DataUserDto();

        try
        {
            var usuario = await _unitOfWork.Usuarios.GetByRefreshTokenAsync(refreshToken);

            if (usuario == null)
            {
                dataUserDto.IsAuthenticated = false;
                dataUserDto.Message = $"Token is not assigned to any user.";
                return dataUserDto;
            }

            var refreshTokenBd = usuario.RefreshTokens.FirstOrDefault(x => x.Token == refreshToken);

            if (refreshTokenBd == null || !refreshTokenBd.IsActive)
            {
                dataUserDto.IsAuthenticated = false;
                dataUserDto.Message = $"Token is not active or not found.";
                return dataUserDto;
            }

            // Revoque the current refresh token
            refreshTokenBd.Revoked = DateTime.UtcNow;
            refreshTokenBd.UpdatedAt = DateTime.UtcNow;
            
            // Generate a new refresh token
            var newRefreshToken = CreateRefreshToken();
            newRefreshToken.UserId = usuario.Id;
            newRefreshToken.CreatedAt = DateTime.UtcNow;
            newRefreshToken.UpdatedAt = DateTime.UtcNow;
            
            // Add the new refresh token to the user
            usuario.RefreshTokens.Add(newRefreshToken);
            usuario.UpdatedAt = DateTime.UtcNow;
            
            // Save changes
            await _unitOfWork.SaveAsync();
            
            // Generate a new Json Web Token
            dataUserDto.IsAuthenticated = true;
            JwtSecurityToken jwtSecurityToken = CreateJwtToken(usuario);
            dataUserDto.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            dataUserDto.Email = usuario.Email;
            dataUserDto.Nombre = usuario.Nombre;
            dataUserDto.Rol = usuario.Rol?.Name;
            dataUserDto.RefreshToken = newRefreshToken.Token;
            dataUserDto.RefreshTokenExpires = newRefreshToken.Expires;
            
            return dataUserDto;
        }
        catch (Exception ex)
        {
            dataUserDto.IsAuthenticated = false;
            dataUserDto.Message = $"Error refreshing token: {ex.Message}";
            return dataUserDto;
        }
    }
    

}
