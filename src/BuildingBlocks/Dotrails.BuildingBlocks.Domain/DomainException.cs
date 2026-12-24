namespace Dotrails.BuildingBlocks.Domain;

public sealed class DomainException(Error error) : Exception(error.Description)
{
    public Error Error { get; } = error;

    public DomainException(string code, string message)
        : this(Error.Validation(code, message))
    {
    }
}
