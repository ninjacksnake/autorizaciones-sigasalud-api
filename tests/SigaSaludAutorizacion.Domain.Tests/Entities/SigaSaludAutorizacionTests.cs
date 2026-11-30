using System.Net;
using SigaSaludAutorizacion.Domain.Entities;
using SigaSaludAutorizacion.Domain.Exceptions;
using Xunit;

namespace SigaSaludAutorizacion.Domain.Tests.Entities;

public class SigaSaludAutorizacionTests
{
    [Fact]
    public void Create_WithoutDetails_ShouldThrowDomainException()
    {
        var affiliateId = Guid.NewGuid();
        var providerId = Guid.NewGuid();
        var details = Array.Empty<SigaSaludAutorizacionDetail>();

        var exception = Assert.Throws<DomainException>(() =>
         new Authorization.Create(affiliateId, providerId, details));
    }

}