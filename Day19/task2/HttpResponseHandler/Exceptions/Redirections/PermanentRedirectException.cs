
using HttpResponseHandler.Exceptions;

namespace HttpResponseHandler.Exceptions.Redirections;

public class PermanentRedirectException : RedirectionException
{
    public PermanentRedirectException(string url, string redirectUrl)
        : base(308, "Permanent Redirect", url, redirectUrl,
            "The resource has permanently moved. HTTP method is preserved.")
    {
    }
}
