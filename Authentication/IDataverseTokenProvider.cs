namespace DataverseMVCIntegration.Authentication;

public interface IDataverseTokenProvider
{
    Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default);
}
