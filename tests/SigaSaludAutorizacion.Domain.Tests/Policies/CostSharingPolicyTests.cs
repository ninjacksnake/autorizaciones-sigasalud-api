using SigaSaludAutorizacion.Domain.Exceptions;
using SigaSaludAutorizacion.Domain.Policies;
using Xunit;

namespace SigaSaludAutorizacion.Domain.Tests.Policies;

public class CostSharingPolicyTests
{
    [Fact]
    public void Standard_ShouldReturn70And30Percentages()
    {
        // Act
        var policy = CostSharingPolicy.Standard;

        // Assert
        Assert.Equal(0.70m, policy.ArsPercentage);
        Assert.Equal(0.30m, policy.AffiliatePercentage);
    }

    [Fact]
    public void Constructor_WithInvalidTotal_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new CostSharingPolicy(0.60m, 0.30m));
    }

    [Fact]
    public void Constructor_WithNegativePercentage_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new CostSharingPolicy(-0.10m, 1.10m));
    }

    [Fact]
    public void Constructor_WithAlternativeDistribution_ShouldAllowCreation()
    {
        // Arrange & Act
        var policy = new CostSharingPolicy(0.80m, 0.20m);

        // Assert
        Assert.Equal(0.80m, policy.ArsPercentage);
        Assert.Equal(0.20m, policy.AffiliatePercentage);
    }

    [Fact]
    public void Constructor_WithPercentageGreaterThanOne_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(() => new CostSharingPolicy(1.10m, 0.00m));
        Assert.Throws<DomainException>(() => new CostSharingPolicy(0.00m, 1.10m));
    }
}