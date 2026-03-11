namespace Domain.Models.Exceptions;

public class CompanyIdMismatchException : BadRequestException
{
    public CompanyIdMismatchException(Guid urlId, Guid dtoId)
        : base($"The company ID in the URL ({urlId}) does not match the ID in the request body ({dtoId})") { }
}
