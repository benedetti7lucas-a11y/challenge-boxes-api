namespace TecnomBoxesApi.Shared.Exceptions;

public class ValidationException : Exception
{
    public Dictionary<string, string[]> Errors { get; }

    public ValidationException() : base("One or more validation failures have occurred.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(Dictionary<string, string[]> errors) : this()
    {
        Errors = errors;
    }
}

public class WorkshopNotFoundException : Exception
{
    public string PlaceId { get; }

    public WorkshopNotFoundException(string placeId)
        : base($"Workshop with ID '{placeId}' was not found or is not active")
    {
        PlaceId = placeId;
    }
}

public class ExternalApiException : Exception
{
    public ExternalApiException(string message) : base(message) { }

    public ExternalApiException(string message, Exception innerException)
        : base(message, innerException) { }
}