
using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler.Exceptions.ClientErrors;

public class ConflictException : ClientErrorException
{
    public ConflictException(string url)
        : base(409, "Conflict", url, "The resource already exists.")
    {
    }
}
