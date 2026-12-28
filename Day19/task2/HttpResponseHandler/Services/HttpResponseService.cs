
using HttpResponseHandler.Models;
using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Exceptions.Redirections;
using HttpResponseHandler.Exceptions.ClientErrors;
using HttpResponseHandler.Exceptions.ServerErrors;

namespace HttpResponseHandler.Services;

public class HttpResponseService
{
    private static int totalRequests;
    private static int successfulResponses;
    private static int redirectionResponses;
    private static int clientErrors;
    private static int serverErrors;

    private readonly List<ApiResponse> history = new();

    private ApiResponse? cachedResponse;

    public IReadOnlyList<ApiResponse> RequestHistory => history;

    public ApiResponse ProcessRequest(
        int statusCode,
        string url,
        string method = "GET")
    {
        return HandleResponse(statusCode, url, method);
    }

    public ApiResponse HandleResponse(
        int statusCode,
        string url = "/api/resource",
        string method = "GET")
    {
        totalRequests++;

        try
        {
            switch (statusCode)
            {
                // SUCCESSFUL RESPONSES
                case 200:
                    return Success(
                        200, "OK",
                        "Request processed successfully.",
                        new { Result = "Success" });

                case 201:
                    return Success(
                        201, "Created",
                        "Resource created successfully.",
                        new { Id = 101 });

                case 202:
                    return Success(
                        202, "Accepted",
                        "Request accepted for processing.",
                        null);

                case 204:
                    return Success(
                        204, "No Content",
                        "Request completed with no content.",
                        null);

                // REDIRECTION RESPONSES
                case 301:
                case 302:
                case 303:
                case 307:
                case 308:
                    RedirectRequest(url, statusCode, method);
                    break;

                case 304:
                    redirectionResponses++;

                    ApiResponse cached = new(
                        304,
                        "Not Modified",
                        "Resource has not changed. Reusing cached response.",
                        cachedResponse?.Data ?? "Previously cached content",
                        DateTime.Now);

                    history.Add(cached);
                    return cached;

                // CLIENT-SIDE ERRORS
                case 400:
                    throw new BadRequestException(url);

                case 401:
                    AuthenticateUser(url);
                    break;

                case 403:
                    AuthorizeUser(url);
                    break;

                case 404:
                    FindResource(url);
                    break;

                case 405:
                    throw new MethodNotAllowedException(url);

                case 408:
                    throw new RequestTimeoutException(url);

                case 409:
                    throw new ConflictException(url);

                case 422:
                    ValidateRequest(url);
                    break;

                case 429:
                    throw new TooManyRequestsException(url);

                // SERVER-SIDE ERRORS
                case 500:
                    throw new InternalServerErrorException(url);

                case 501:
                    throw new HttpResponseHandler.Exceptions.ServerErrors.NotImplementedException(url);

                case 502:
                    throw new BadGatewayException(url);

                case 503:
                    throw new ServiceUnavailableException(url);

                case 504:
                    throw new GatewayTimeoutException(url);

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(statusCode),
                        "Unsupported HTTP status code.");
            }

            throw new InvalidOperationException(
                "Unexpected response processing state.");
        }
        catch (HttpResponseException ex)
        {
            RecordException(ex);

            // Rethrow the original exception.
            throw;
        }
    }

    private ApiResponse Success(
        int code,
        string name,
        string message,
        object? data)
    {
        successfulResponses++;

        ApiResponse response = new(
            code,
            name,
            message,
            data,
            DateTime.Now);

        history.Add(response);

        // Save successful response for future 304 requests.
        cachedResponse = response;

        return response;
    }

    public void ValidateRequest(string url = "/api/register")
    {
        throw new UnprocessableContentException(url);
    }

    public void AuthenticateUser(string url = "/api/login")
    {
        throw new UnauthorizedException(url);
    }

    public void AuthorizeUser(string url = "/api/admin")
    {
        throw new ForbiddenException(url);
    }

    public void FindResource(string url = "/api/resource/999")
    {
        throw new NotFoundException(url);
    }

    public void RedirectRequest(
        string url,
        int statusCode,
        string method = "GET")
    {
        switch (statusCode)
        {
            case 301:
                throw new MovedPermanentlyException(
                    url, "/api/v2/resource");

            case 302:
                throw new FoundRedirectException(
                    url, "/api/temporary/resource");

            case 303:
                throw new SeeOtherException(
                    url, "/api/result");

            case 307:
                Console.WriteLine(
                    $"Temporary redirect: HTTP method {method} is preserved.");

                throw new TemporaryRedirectException(
                    url, "/api/temp/resource");

            case 308:
                Console.WriteLine(
                    $"Permanent redirect: HTTP method {method} is preserved.");

                throw new PermanentRedirectException(
                    url, "/api/new/resource");

            default:
                throw new ArgumentOutOfRangeException(
                    nameof(statusCode));
        }
    }

    private void RecordException(HttpResponseException ex)
    {
        ApiResponse response = new(
            ex.StatusCode,
            ex.StatusName,
            ex.Message,
            ex.GetType().Name,
            ex.Timestamp);

        history.Add(response);

        if (ex is RedirectionException)
        {
            redirectionResponses++;
        }
        else if (ex is ClientErrorException)
        {
            clientErrors++;
        }
        else if (ex is ServerErrorException)
        {
            serverErrors++;
        }
    }

    public void DisplayResponse(ApiResponse response)
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("              HTTP RESPONSE");
        Console.WriteLine("========================================");

        Console.WriteLine($"Status Code : {response.StatusCode}");
        Console.WriteLine($"Status Name : {response.StatusName}");
        Console.WriteLine($"Message     : {response.Message}");
        Console.WriteLine($"Data        : {response.Data ?? "null"}");
        Console.WriteLine($"Timestamp   : {response.Timestamp}");

        Console.WriteLine("\nRecord ToString():");
        Console.WriteLine(response);
    }

    public (int TotalRequests,
        int SuccessfulResponses,
        int RedirectionResponses,
        int ClientSideErrors,
        int ServerSideErrors) GetResponseStatistics()
    {
        return (
            totalRequests,
            successfulResponses,
            redirectionResponses,
            clientErrors,
            serverErrors
        );
    }
}
