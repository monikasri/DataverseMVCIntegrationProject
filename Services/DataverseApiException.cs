namespace DataverseMVCIntegration.Services;

public sealed class DataverseApiException : Exception
{
    public DataverseApiException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
