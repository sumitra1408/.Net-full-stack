
using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler.Exceptions.ServerErrors;

public class BadGatewayException : ServerErrorException
{
    public BadGatewayException(string url)
        : base(502, "Bad Gateway", url, "Invalid response received from an upstream server.")
    {
    }
}
