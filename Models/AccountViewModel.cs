namespace DataverseMVCIntegration.Models;

public sealed class AccountViewModel
{
    public Guid AccountId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? EmailAddress { get; init; }
    public string? Telephone { get; init; }
}
