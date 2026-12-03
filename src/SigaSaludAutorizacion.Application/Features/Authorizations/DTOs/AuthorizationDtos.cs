namespace SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;

public sealed record AuthorizationDetailItemRequest(
    Guid ServiceTypeId,
    decimal ClaimedAmount);

public sealed record AuthorizationDetailItemDto(
    Guid Id,
    Guid ServiceTypeId,
    string ServiceTypeCode,
    string ServiceTypeName,
    decimal ClaimedAmount,
    decimal ArsAmount,
    decimal AffiliateAmount);

public sealed record AuthorizationSummaryDto(
    Guid Id,
    Guid AffiliateId,
    string AffiliateFullName,
    string AffiliateIdentification,
    Guid ProviderId,
    string ProviderName,
    string ProviderTypeName,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    int ServicesCount,
    decimal TotalClaimedAmount,
    decimal TotalArsAmount,
    decimal TotalAffiliateAmount);

public sealed record AuthorizationDetailResponse(
    Guid Id,
    Guid AffiliateId,
    string AffiliateFullName,
    string AffiliateIdentification,
    Guid ProviderId,
    string ProviderName,
    string ProviderTypeName,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    string? RowVersion,
    decimal TotalClaimedAmount,
    decimal TotalArsAmount,
    decimal TotalAffiliateAmount,
    IReadOnlyList<AuthorizationDetailItemDto> Details);

public sealed record CatalogItemDto(
    Guid Id,
    string Code,
    string Name,
    bool IsActive);

public sealed record ContractingPartyDto(
    Guid Id,
    string Code,
    string Name,
    string TaxIdentificationNumber,
    bool IsActive);

public sealed record BrokerDto(
    Guid Id,
    string Code,
    string Name,
    string IdentificationNumber,
    bool IsActive);

public sealed record AffiliateCatalogDto(
    Guid Id,
    Guid ContractingPartyId,
    Guid BrokerId,
    string FirstName,
    string LastName,
    string IdentificationNumber,
    bool IsActive);

public sealed record ProviderCatalogDto(
    Guid Id,
    Guid ProviderTypeId,
    string ProviderTypeName,
    string Name,
    string IdentificationNumber,
    bool IsActive);

public sealed record CatalogsResponse(
    IReadOnlyList<CatalogItemDto> ProviderTypes,
    IReadOnlyList<CatalogItemDto> ServiceTypes,
    IReadOnlyList<ContractingPartyDto> ContractingParties,
    IReadOnlyList<BrokerDto> Brokers,
    IReadOnlyList<AffiliateCatalogDto> Affiliates,
    IReadOnlyList<ProviderCatalogDto> Providers);
