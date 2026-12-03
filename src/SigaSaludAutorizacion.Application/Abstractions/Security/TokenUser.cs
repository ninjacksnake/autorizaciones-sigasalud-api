namespace SigaSaludAutorizacion.Application.Abstractions.Security;

    public sealed record TokenUser
    (
        Guid Id,
        string Email,
        IReadOnlyCollection<string> Roles,
        IReadOnlyCollection<string> Permissions
    );
