using System.Text.Json;
using DataverseMVCIntegration.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace DataverseMVCIntegration.Controllers;

public sealed class AccountsController : Controller
{
    private readonly IDataverseService _dataverseService;
    private readonly ILogger<AccountsController> _logger;

    public AccountsController(
        IDataverseService dataverseService,
        ILogger<AccountsController> logger)
    {
        _dataverseService = dataverseService;
        _logger = logger;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            var accounts = await _dataverseService.GetAccountsAsync(cancellationToken);
            return View(accounts);
        }
        catch (DataverseApiException exception)
        {
            _logger.LogError(exception, "Unable to list Dataverse accounts.");
            ViewBag.ErrorMessage = exception.Message;
            return View(Array.Empty<Models.AccountViewModel>());
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(exception, "Dataverse authentication configuration is invalid.");
            ViewBag.ErrorMessage = exception.Message;
            return View(Array.Empty<Models.AccountViewModel>());
        }
        catch (MsalException exception)
        {
            _logger.LogError(exception, "Unable to acquire a Microsoft Entra access token.");
            ViewBag.ErrorMessage = "Microsoft Entra ID authentication failed. Check the Azure app registration and Dataverse configuration.";
            return View(Array.Empty<Models.AccountViewModel>());
        }
        catch (JsonException exception)
        {
            _logger.LogError(exception, "The Dataverse Web API returned an invalid JSON response.");
            ViewBag.ErrorMessage = "Dataverse returned an unexpected response.";
            return View(Array.Empty<Models.AccountViewModel>());
        }
    }

    public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var account = await _dataverseService.GetAccountAsync(id, cancellationToken);

            if (account is null)
            {
                return NotFound();
            }

            return View(account);
        }
        catch (DataverseApiException exception)
        {
            _logger.LogError(exception, "Unable to retrieve Dataverse account {AccountId}.", id);
            ViewBag.ErrorMessage = exception.Message;
            return View("DetailsError");
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(exception, "Dataverse authentication configuration is invalid.");
            ViewBag.ErrorMessage = exception.Message;
            return View("DetailsError");
        }
        catch (MsalException exception)
        {
            _logger.LogError(exception, "Unable to acquire a Microsoft Entra access token.");
            ViewBag.ErrorMessage = "Microsoft Entra ID authentication failed. Check the Azure app registration and Dataverse configuration.";
            return View("DetailsError");
        }
        catch (JsonException exception)
        {
            _logger.LogError(exception, "The Dataverse Web API returned an invalid JSON response.");
            ViewBag.ErrorMessage = "Dataverse returned an unexpected response.";
            return View("DetailsError");
        }
    }
}
