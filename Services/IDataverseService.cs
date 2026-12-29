using DataverseMVCIntegration.Models;

namespace DataverseMVCIntegration.Services;

public interface IDataverseService
{
    Task<IReadOnlyList<AccountViewModel>> GetAccountsAsync(CancellationToken cancellationToken = default);
    Task<AccountViewModel?> GetAccountAsync(Guid accountId, CancellationToken cancellationToken = default);
}
