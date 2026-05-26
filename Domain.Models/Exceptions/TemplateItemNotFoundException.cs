namespace Domain.Models.Exceptions;

public sealed class TemplateItemNotFoundException : NotFoundException
{
    public TemplateItemNotFoundException(Guid id)
        : base($"Template item with id '{id}' was not found.")
    {
    }
}
