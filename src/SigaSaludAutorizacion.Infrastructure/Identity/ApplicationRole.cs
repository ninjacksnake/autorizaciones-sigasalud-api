using Microsoft.AspNetCore.Identity;

namespace SigaSaludAutorizacion.Infrastructure.Identity;
public sealed class ApplicationRole : IdentityRole<Guid>
{
    public string? Description { get; set; }
}