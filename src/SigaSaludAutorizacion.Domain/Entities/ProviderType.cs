namespace SigaSaludAutorizacion.Domain.Entities;

public sealed class ProviderType : CatalogEntity
{
    private ProviderType() { }

    public ProviderType(string code, string name) : base(code, name)
    {
    }
}