using System;
using System.ComponentModel.DataAnnotations;

namespace Api.DTOs.Auth;

public class AddRoleDto
{
    [Required]
    public string? Email { get; set; }
    [Required]
    public string? RoleName { get; set; }

}
