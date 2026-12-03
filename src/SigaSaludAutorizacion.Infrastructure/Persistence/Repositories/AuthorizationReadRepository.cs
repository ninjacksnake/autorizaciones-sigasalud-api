using System.Text;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SigaSaludAutorizacion.Application.Abstractions.Persistence;
using SigaSaludAutorizacion.Application.Commons.Models;
using SigaSaludAutorizacion.Application.Features.Authorizations.DTOs;
using SigaSaludAutorizacion.Application.Features.Authorizations.Queries.GetAuthorizations;

namespace SigaSaludAutorizacion.Infrastructure.Persistence.Repositories;

public sealed class AuthorizationReadRepository : IAuthorizationReadRepository
{
    private readonly string _connectionString;

    public AuthorizationReadRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("SigaSaludAuthorization")
            ?? throw new InvalidOperationException("Connection string 'SigaSaludAuthorization' not found.");
    }

    public async Task<PagedResult<AuthorizationSummaryDto>> GetPagedAsync(
        GetAuthorizationsQuery query,
        CancellationToken cancellationToken = default)
    {
        var whereClause = new StringBuilder("WHERE 1 = 1");
        var parameters = new DynamicParameters();

        if (query.AffiliateId.HasValue)
        {
            whereClause.Append(" AND a.AffiliateId = @AffiliateId");
            parameters.Add("AffiliateId", query.AffiliateId.Value);
        }

        if (query.ProviderId.HasValue)
        {
            whereClause.Append(" AND a.ProviderId = @ProviderId");
            parameters.Add("ProviderId", query.ProviderId.Value);
        }

        if (query.ServiceTypeId.HasValue)
        {
            whereClause.Append(
                " AND EXISTS (SELECT 1 FROM AuthorizationDetails dFilter WHERE dFilter.AuthorizationId = a.Id AND dFilter.ServiceTypeId = @ServiceTypeId)");
            parameters.Add("ServiceTypeId", query.ServiceTypeId.Value);
        }

        if (query.IsActive.HasValue)
        {
            whereClause.Append(" AND a.IsActive = @IsActive");
            parameters.Add("IsActive", query.IsActive.Value);
        }

        if (query.FromDateUtc.HasValue)
        {
            whereClause.Append(" AND a.CreatedAt >= @FromDateUtc");
            parameters.Add("FromDateUtc", query.FromDateUtc.Value);
        }

        if (query.ToDateUtc.HasValue)
        {
            whereClause.Append(" AND a.CreatedAt <= @ToDateUtc");
            parameters.Add("ToDateUtc", query.ToDateUtc.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            whereClause.Append(
                " AND (aff.FirstName LIKE @SearchPattern OR aff.LastName LIKE @SearchPattern OR aff.IdentificationNumber LIKE @SearchPattern OR p.Name LIKE @SearchPattern OR CAST(a.Id AS nvarchar(36)) LIKE @SearchPattern)");
            parameters.Add("SearchPattern", $"%{query.Search.Trim()}%");
        }

        var offset = (query.Page - 1) * query.PageSize;
        parameters.Add("Offset", offset);
        parameters.Add("PageSize", query.PageSize);

        var sql = $"""
            SELECT COUNT(1)
            FROM Authorizations a
            INNER JOIN Affiliates aff ON aff.Id = a.AffiliateId
            INNER JOIN Providers p ON p.Id = a.ProviderId
            {whereClause};

            SELECT
                a.Id,
                a.AffiliateId,
                CONCAT(aff.FirstName, ' ', aff.LastName) AS AffiliateFullName,
                aff.IdentificationNumber AS AffiliateIdentification,
                a.ProviderId,
                p.Name AS ProviderName,
                pt.Name AS ProviderTypeName,
                a.IsActive,
                a.CreatedAt,
                a.UpdatedAt,
                COALESCE(agg.ServicesCount, 0) AS ServicesCount,
                COALESCE(agg.TotalClaimedAmount, 0) AS TotalClaimedAmount,
                COALESCE(agg.TotalArsAmount, 0) AS TotalArsAmount,
                COALESCE(agg.TotalAffiliateAmount, 0) AS TotalAffiliateAmount
            FROM Authorizations a
            INNER JOIN Affiliates aff ON aff.Id = a.AffiliateId
            INNER JOIN Providers p ON p.Id = a.ProviderId
            INNER JOIN ProviderTypes pt ON pt.Id = p.ProviderTypeId
            OUTER APPLY (
                SELECT
                    COUNT(1) AS ServicesCount,
                    SUM(d.ClaimedAmount) AS TotalClaimedAmount,
                    SUM(d.ArsAmount) AS TotalArsAmount,
                    SUM(d.AffiliateAmount) AS TotalAffiliateAmount
                FROM AuthorizationDetails d
                WHERE d.AuthorizationId = a.Id
            ) agg
            {whereClause}
            ORDER BY a.CreatedAt DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(sql, parameters, cancellationToken: cancellationToken);
        await using var multi = await connection.QueryMultipleAsync(command);

        var totalCount = await multi.ReadSingleAsync<int>();
        var items = (await multi.ReadAsync<AuthorizationSummaryDto>()).AsList();

        return new PagedResult<AuthorizationSummaryDto>(items, query.Page, query.PageSize, totalCount);
    }

    public async Task<AuthorizationDetailResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT
                a.Id,
                a.AffiliateId,
                CONCAT(aff.FirstName, ' ', aff.LastName) AS AffiliateFullName,
                aff.IdentificationNumber AS AffiliateIdentification,
                a.ProviderId,
                p.Name AS ProviderName,
                pt.Name AS ProviderTypeName,
                a.IsActive,
                a.CreatedAt,
                a.UpdatedAt,
                a.RowVersion
            FROM Authorizations a
            INNER JOIN Affiliates aff ON aff.Id = a.AffiliateId
            INNER JOIN Providers p ON p.Id = a.ProviderId
            INNER JOIN ProviderTypes pt ON pt.Id = p.ProviderTypeId
            WHERE a.Id = @Id;

            SELECT
                d.Id,
                d.ServiceTypeId,
                st.Code AS ServiceTypeCode,
                st.Name AS ServiceTypeName,
                d.ClaimedAmount,
                d.ArsAmount,
                d.AffiliateAmount
            FROM AuthorizationDetails d
            INNER JOIN ServiceTypes st ON st.Id = d.ServiceTypeId
            WHERE d.AuthorizationId = @Id
            ORDER BY st.Name;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken);
        await using var multi = await connection.QueryMultipleAsync(command);

        var header = await multi.ReadSingleOrDefaultAsync<AuthorizationHeaderRow>();
        if (header is null)
        {
            return null;
        }

        var details = (await multi.ReadAsync<AuthorizationDetailItemDto>()).AsList();

        return new AuthorizationDetailResponse(
            header.Id,
            header.AffiliateId,
            header.AffiliateFullName,
            header.AffiliateIdentification,
            header.ProviderId,
            header.ProviderName,
            header.ProviderTypeName,
            header.IsActive,
            header.CreatedAt,
            header.UpdatedAt,
            header.RowVersion is { Length: > 0 } ? Convert.ToBase64String(header.RowVersion) : null,
            details.Sum(d => d.ClaimedAmount),
            details.Sum(d => d.ArsAmount),
            details.Sum(d => d.AffiliateAmount),
            details);
    }

    public async Task<CatalogsResponse> GetCatalogsAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, Code, Name, IsActive FROM ProviderTypes ORDER BY Name;
            SELECT Id, Code, Name, IsActive FROM ServiceTypes ORDER BY Name;
            SELECT Id, Code, Name, TaxIdentificationNumber, IsActive FROM ContractingParties ORDER BY Name;
            SELECT Id, Code, Name, IdentificationNumber, IsActive FROM Brokers ORDER BY Name;
            SELECT Id, ContractingPartyId, BrokerId, FirstName, LastName, IdentificationNumber, IsActive FROM Affiliates ORDER BY FirstName, LastName;
            SELECT p.Id, p.ProviderTypeId, pt.Name AS ProviderTypeName, p.Name, p.IdentificationNumber, p.IsActive
            FROM Providers p
            INNER JOIN ProviderTypes pt ON pt.Id = p.ProviderTypeId
            ORDER BY p.Name;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        await using var multi = await connection.QueryMultipleAsync(command);

        var providerTypes = (await multi.ReadAsync<CatalogItemDto>()).AsList();
        var serviceTypes = (await multi.ReadAsync<CatalogItemDto>()).AsList();
        var contractingParties = (await multi.ReadAsync<ContractingPartyDto>()).AsList();
        var brokers = (await multi.ReadAsync<BrokerDto>()).AsList();
        var affiliates = (await multi.ReadAsync<AffiliateCatalogDto>()).AsList();
        var providers = (await multi.ReadAsync<ProviderCatalogDto>()).AsList();

        return new CatalogsResponse(
            providerTypes,
            serviceTypes,
            contractingParties,
            brokers,
            affiliates,
            providers);
    }

    private sealed class AuthorizationHeaderRow
    {
        public Guid Id { get; init; }
        public Guid AffiliateId { get; init; }
        public string AffiliateFullName { get; init; } = string.Empty;
        public string AffiliateIdentification { get; init; } = string.Empty;
        public Guid ProviderId { get; init; }
        public string ProviderName { get; init; } = string.Empty;
        public string ProviderTypeName { get; init; } = string.Empty;
        public bool IsActive { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
        public byte[]? RowVersion { get; init; }
    }
}
