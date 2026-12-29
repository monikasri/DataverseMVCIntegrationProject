using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using DataverseMVCIntegration.Authentication;
using DataverseMVCIntegration.Models;

namespace DataverseMVCIntegration.Services;

public sealed class DataverseService : IDataverseService
{
    private readonly HttpClient _httpClient;
    private readonly IDataverseTokenProvider _tokenProvider;
    private readonly ILogger<DataverseService> _logger;

    public DataverseService(
        HttpClient httpClient,
        IDataverseTokenProvider tokenProvider,
        ILogger<DataverseService> logger)
    {
        _httpClient = httpClient;
        _tokenProvider = tokenProvider;
        _logger = logger;
    }

    public async Task<IReadOnlyList<AccountViewModel>> GetAccountsAsync(CancellationToken cancellationToken = default)
    {
        const string requestUri = "api/data/v9.2/accounts?$select=accountid,name,emailaddress1,telephone1&$orderby=name asc&$top=100";

        using var response = await SendAsync(HttpMethod.Get, requestUri, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            await ThrowApiExceptionAsync(response, cancellationToken);
        }

        var payload = await response.Content.ReadFromJsonAsync<DataverseAccountCollection>(
            cancellationToken: cancellationToken);

        return payload?.Value
            .Select(ToViewModel)
            .ToList() ?? [];
    }

    public async Task<AccountViewModel?> GetAccountAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        var requestUri = $"api/data/v9.2/accounts({accountId:D})?$select=accountid,name,emailaddress1,telephone1";

        using var response = await SendAsync(HttpMethod.Get, requestUri, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        if (!response.IsSuccessStatusCode)
        {
            await ThrowApiExceptionAsync(response, cancellationToken);
        }

        var account = await response.Content.ReadFromJsonAsync<DataverseAccount>(
            cancellationToken: cancellationToken);

        return account is null ? null : ToViewModel(account);
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string requestUri,
        CancellationToken cancellationToken)
    {
        var accessToken = await _tokenProvider.GetAccessTokenAsync(cancellationToken);

        using var request = new HttpRequestMessage(method, requestUri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        request.Headers.Add("Prefer", "odata.include-annotations=OData.Community.Display.V1.FormattedValue");

        try
        {
            return await _httpClient.SendAsync(request, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(exception, "HTTP request to the Dataverse Web API failed.");
            throw new DataverseApiException("Could not communicate with the Dataverse Web API.", exception);
        }
    }

    private async Task ThrowApiExceptionAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        _logger.LogWarning(
            "Dataverse Web API returned {StatusCode} for {RequestUri}. Response: {ResponseBody}",
            (int)response.StatusCode,
            response.RequestMessage?.RequestUri,
            body);

        throw new DataverseApiException(
            $"Dataverse Web API returned {(int)response.StatusCode} ({response.ReasonPhrase}).");
    }

    private static AccountViewModel ToViewModel(DataverseAccount account) => new()
    {
        AccountId = account.AccountId,
        Name = string.IsNullOrWhiteSpace(account.Name) ? "(Unnamed account)" : account.Name,
        EmailAddress = account.EmailAddress,
        Telephone = account.Telephone
    };
}
