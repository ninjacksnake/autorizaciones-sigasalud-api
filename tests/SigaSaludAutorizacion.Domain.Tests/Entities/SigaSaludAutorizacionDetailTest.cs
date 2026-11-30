using SigaSaludAutorizacion.Domain.Entities;
using SigaSaludAutorizacion.Domain.Exceptions;
using SigaSaludAutorizacion.Domain.Policies;
using Xunit;

namespace SigaSaludAutorizacion.Domain.Tests.Entities;
public class SigaSaludAutorizacionDetailTest
{
    private readonly CostSharingPolicy _policy = CostSharingPolicy.Standard;

    [Fact]
    public void Create_WithValidAmount_ShouldCalculateSharedAmounts()
    {
        // using AAA
        // Arrange
        var serviceTypeId = Guid.NewGuid();
        
        
        // Act
        var detail = AuthorizationDetail.Create(
            serviceTypeId, 
            100.01m, 
            _policy);

        // Assert
        Assert.Equal(100.01m, detail.ClaimedAmount);
        Assert.Equal(70.01m, detail.ArsAmount);
        Assert.Equal(30.00m, detail.AffiliateAmount);   
    }

    [Fact]
    public void Create_WithNegativeClaimedAmount_ShouldThrowDomainException()
    {
        // Arrange
        var serviceTypeId = Guid.NewGuid();
        var negativeClaimedAmount = -100m;

        // Act & Assert
        var exception = Assert.Throws<DomainException>(() =>
            AuthorizationDetail.Create(
                serviceTypeId, 
                negativeClaimedAmount, 
                _policy));
        
        Assert.Equal("ClaimedAmount no puede ser menor o igual a cero", exception.Message);
    }

    [Fact]
    public void Create_WithMoreThanTwoDecimalPlaces_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() =>
        {
            AuthorizationDetail.Create(
                Guid.NewGuid(), 
                100.123m, 
                _policy);
        });    
    }

    [Fact]
    public void Create_WithZeroAmount_ShouldThrowDomainException()
    {
        // Arrange
        var serviceTypeId = Guid.NewGuid();
     

        // Act 
        var detail = AuthorizationDetail.Create(
                serviceTypeId, 
                100.01m, 
                _policy);
    // Assert
        Assert.Equal(0m, detail.ArsAmount);
        Assert.Equal(0m, detail.AffiliateAmount);
    }

}