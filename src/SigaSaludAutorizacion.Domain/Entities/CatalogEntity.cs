using SigaSaludAutorizacion.Domain.Exceptions;

namespace SigaSaludAutorizacion.Domain.Entities;

public abstract class CatalogEntity
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    // public DateTime CreatedAt { get; private set; } // Fecha de creación del catálogo Formato UTC
    protected CatalogEntity()
    {
    }
    protected CatalogEntity(string code, string name)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("El código del catálogo no puede estar vacío.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre del catálogo no puede estar vacío.");

        Id = Guid.NewGuid();
        Code = code.Trim();
        Name = name.Trim();
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}