
using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler.Exceptions.ClientErrors;

public class TooManyRequestsException : ClientErrorException
{
    public TooManyRequestsException(string url)
        : base(429, "Too Many Requests", url, "Request limit exceeded. Please try again later.")
    {
    }
}
