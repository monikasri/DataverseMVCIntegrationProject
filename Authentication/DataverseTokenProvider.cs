using DataverseMVCIntegration.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;

namespace DataverseMVCIntegration.Authentication;

public sealed class DataverseTokenProvider : IDataverseTokenProvider
{
    private readonly IConfidentialClientApplication _clientApplication;
    private readonly string _scope;

    public DataverseTokenProvider(IOptions<DataverseOptions> options)
    {
        var dataverse = options.Value;

        if (!dataverse.IsConfigured)
        {
            throw new InvalidOperationException(
                "Dataverse configuration is incomplete. Configure Dataverse:BaseUrl, Dataverse:TenantId, Dataverse:ClientId, and Dataverse:ClientSecret.");
        }

        _scope = $"{dataverse.BaseUrl.TrimEnd('/')}/.default";
        _clientApplication = ConfidentialClientApplicationBuilder
            .Create(dataverse.ClientId)
            .WithAuthority(AzureCloudInstance.AzurePublic, dataverse.TenantId)
            .WithClientSecret(dataverse.ClientSecret)
            .Build();
    }

    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        var result = await _clientApplication
            .AcquireTokenForClient(new[] { _scope })
            .ExecuteAsync(cancellationToken);

        return result.AccessToken;
    }
}
