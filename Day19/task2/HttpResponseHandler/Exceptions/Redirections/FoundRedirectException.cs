
using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler.Exceptions.Redirections;

public class FoundRedirectException : RedirectionException
{
    public FoundRedirectException(string url, string redirectUrl)
        : base(302, "Found", url, redirectUrl,
            "The requested resource was found at another location.")
    {
    }
}
