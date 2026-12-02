using Microsoft.AspNetCore.Identity;

namespace SigaSaludAutorizacion.Infrastructure.Identity;
public sealed class ApplicationRole : IdentityRole
{
    public string? Description { get; set; }
}