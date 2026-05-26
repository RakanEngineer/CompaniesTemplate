namespace Domain.Models.Exceptions;

public sealed class TemplateItemIdMismatchException : BadRequestException
{
    public TemplateItemIdMismatchException(Guid routeId, Guid bodyId)
        : base($"Route id '{routeId}' does not match payload id '{bodyId}'.")
    {
    }
}
