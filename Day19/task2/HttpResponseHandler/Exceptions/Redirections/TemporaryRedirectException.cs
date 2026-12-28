
using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler.Exceptions.Redirections;

public class TemporaryRedirectException : RedirectionException
{
    public TemporaryRedirectException(string url, string redirectUrl)
        : base(307, "Temporary Redirect", url, redirectUrl,
            "The resource is temporarily available at another location. HTTP method is preserved.")
    {
    }
}
