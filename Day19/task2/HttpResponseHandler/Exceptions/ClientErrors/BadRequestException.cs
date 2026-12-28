
using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler.Exceptions.ClientErrors;

public class BadRequestException : ClientErrorException
{
    public BadRequestException(string url)
        : base(400, "Bad Request", url, "Invalid request data.")
    {
    }
}
