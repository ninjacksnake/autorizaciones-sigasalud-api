
using SigaSaludAutorizacion.Domain.Entities;
using SigaSaludAutorizacion.Domain.Exceptions;
using SigaSaludAutorizacion.Domain.Policies;
using Xunit;    

namespace SigaSaludAutorizacion.Domain.Tests.Entities;

public class SigaSaludAutorizacionTests
{
    [Fact]
    public void Create_WithoutDetails_ShouldThrowDomainException()
    {
        var affiliateId = Guid.NewGuid();
        var providerId = Guid.NewGuid();
        var details = Array.Empty<AuthorizationDetail>();

        var exception = Assert.Throws<DomainException>(() =>
         Authorization.Create(affiliateId, providerId, details));
    }

    [Fact]
    public void Create_WithValidDetails_ShouldCreateActiveAuthorization()
    {
        // Arrange
        var details = AuthorizationDetail.Create(
            Guid.NewGuid(), 
            1000m, 
            CostSharingPolicy.Standard);

        //  Act
        var authorization = Authorization.Create(
            Guid.NewGuid(), 
            Guid.NewGuid(), 
            new[] { details });
    
        // Assert
        Assert.NotEqual(Guid.Empty, authorization.Id);
        Assert.True(authorization.IsActive);
        Assert.Single(authorization.Details);
    }

    [Fact]
    public void Create_WithInvalidAffiliateId_ShouldThrowDomainException()
    {
        var providerId = Guid.NewGuid();
        var details = AuthorizationDetail.Create(
            Guid.NewGuid(), 
            1000m, 
            CostSharingPolicy.Standard);

        var exception = Assert.Throws<DomainException>(() =>
         Authorization.Create(Guid.Empty, providerId, new[] { details }));
    }


[Fact]
public void AddDetail_ShouldAddNewService()
    {
      var firstDetail = AuthorizationDetail.Create(
            Guid.NewGuid(), 
            1000m, 
            CostSharingPolicy.Standard);

        var authorization = Authorization.Create(
            Guid.NewGuid(), 
            Guid.NewGuid(), 
            new[] { firstDetail });

        var secondDetail = AuthorizationDetail.Create(
            Guid.NewGuid(), 
            500m, 
            CostSharingPolicy.Standard);

        authorization.AddDetail(secondDetail);

        Assert.Equal(2, authorization.Details.Count);  
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        var detail = AuthorizationDetail.Create(
            Guid.NewGuid(), 
            1000m, 
            CostSharingPolicy.Standard);

        var authorization = Authorization.Create(
            Guid.NewGuid(), 
            Guid.NewGuid(), 
            new[] { detail });

        authorization.Deactivate();

        Assert.False(authorization.IsActive);
        Assert.NotNull(authorization.UpdatedAt);
    }

    [Fact]
    public void Update_WhenActive_ShouldReplaceDetailsAndSetUpdatedAt()
    {
        var initialDetail = AuthorizationDetail.Create(Guid.NewGuid(), 1000m, CostSharingPolicy.Standard);
        var authorization = Authorization.Create(Guid.NewGuid(), Guid.NewGuid(), new[] { initialDetail }, " key-1 ");

        Assert.Equal("key-1", authorization.IdempotencyKey);

        var newAffiliateId = Guid.NewGuid();
        var newProviderId = Guid.NewGuid();
        var newDetail = AuthorizationDetail.Create(Guid.NewGuid(), 500m, CostSharingPolicy.Standard);

        authorization.Update(newAffiliateId, newProviderId, new[] { newDetail });

        Assert.Equal(newAffiliateId, authorization.AffiliateId);
        Assert.Equal(newProviderId, authorization.ProviderId);
        Assert.Single(authorization.Details);
        Assert.Equal(500m, authorization.Details.Single().ClaimedAmount);
        Assert.NotNull(authorization.UpdatedAt);
    }

    [Fact]
    public void Update_OrAddDetail_WhenInactive_ShouldThrowDomainException()
    {
        var detail = AuthorizationDetail.Create(Guid.NewGuid(), 1000m, CostSharingPolicy.Standard);
        var authorization = Authorization.Create(Guid.NewGuid(), Guid.NewGuid(), new[] { detail });
        authorization.Deactivate();

        // Calling Deactivate again should be idempotent
        authorization.Deactivate();

        var extra = AuthorizationDetail.Create(Guid.NewGuid(), 200m, CostSharingPolicy.Standard);
        Assert.Throws<DomainException>(() => authorization.AddDetail(extra));
        Assert.Throws<DomainException>(() =>
            authorization.Update(Guid.NewGuid(), Guid.NewGuid(), new[] { extra }));
    }
}