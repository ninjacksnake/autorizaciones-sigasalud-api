namespace SigaSaludAutorizacion.Domain.Entities;
public sealed class ServiceType : CatalogEntity
{
    private ServiceType() { }

    public ServiceType(string code, string name) : base(code, name)
    {
    }
}