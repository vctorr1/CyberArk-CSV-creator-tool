using CyberArkCsvGenerator.Domain.Models;

namespace CyberArkCsvGenerator.Application.Abstractions;

public interface IUserCatalogRepository
{
    Task<UserCatalogOverrides> GetAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(UserCatalogOverrides overrides, CancellationToken cancellationToken = default);
}
