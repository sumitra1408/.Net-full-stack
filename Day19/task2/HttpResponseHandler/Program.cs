
using HttpResponseHandler.Services;
using HttpResponseHandler.Models;
using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Exceptions.Redirections;
using HttpResponseHandler.Exceptions.ClientErrors;
using HttpResponseHandler.Exceptions.ServerErrors;

HttpResponseService service = new();

bool running = true;

while (running)
{
    Console.WriteLine("\n========================================");
    Console.WriteLine("      HTTP RESPONSE HANDLING SYSTEM");
    Console.WriteLine("========================================");

    Console.WriteLine("1. Simulate Successful Response");
    Console.WriteLine("2. Simulate Redirection Response");
    Console.WriteLine("3. Simulate Client-Side Error");
    Console.WriteLine("4. Simulate Server-Side Error");
    Console.WriteLine("5. Enter Custom HTTP Status Code");
    Console.WriteLine("6. Display Request History");
    Console.WriteLine("7. Display Response Statistics");
    Console.WriteLine("8. Exit");

    Console.Write("Enter your choice: ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Enter a valid number.");
        continue;
    }

    if (choice == 8)
    {
        running = false;
        Console.WriteLine("Thank you for using HTTP Response Handling System!");
        continue;
    }

    if (choice == 6)
    {
        Console.WriteLine("\n===== REQUEST HISTORY =====");

        if (service.RequestHistory.Count == 0)
        {
            Console.WriteLine("No request history available.");
        }
        else
        {
            foreach (ApiResponse item in service.RequestHistory)
            {
                Console.WriteLine(item);
                Console.WriteLine("-------------------------");
            }
        }

        continue;
    }

    if (choice == 7)
    {
        var stats = service.GetResponseStatistics();

        Console.WriteLine("\n===== RESPONSE STATISTICS =====");
        Console.WriteLine($"Total Requests        : {stats.TotalRequests}");
        Console.WriteLine($"Successful Responses  : {stats.SuccessfulResponses}");
        Console.WriteLine($"Redirection Responses : {stats.RedirectionResponses}");
        Console.WriteLine($"Client-Side Errors    : {stats.ClientSideErrors}");
        Console.WriteLine($"Server-Side Errors    : {stats.ServerSideErrors}");

        continue;
    }

    int[] codes = choice switch
    {
        1 => new[] { 200, 201, 202, 204 },
        2 => new[] { 301, 302, 303, 304, 307, 308 },
        3 => new[] { 400, 401, 403, 404, 405, 408, 409, 422, 429 },
        4 => new[] { 500, 501, 502, 503, 504 },
        _ => Array.Empty<int>()
    };

    int statusCode;

    if (choice >= 1 && choice <= 4)
    {
        Console.WriteLine(
            "\nAvailable Status Codes: " + string.Join(", ", codes));

        Console.Write("Enter Status Code: ");

        if (!int.TryParse(Console.ReadLine(), out statusCode) ||
            !codes.Contains(statusCode))
        {
            Console.WriteLine("Invalid status code for this category.");
            continue;
        }
    }
    else if (choice == 5)
    {
        Console.Write("Enter HTTP Status Code: ");

        if (!int.TryParse(Console.ReadLine(), out statusCode))
        {
            Console.WriteLine("Invalid status code.");
            continue;
        }
    }
    else
    {
        Console.WriteLine("Invalid menu choice.");
        continue;
    }

    Console.Write("Enter Request URL: ");
    string url = Console.ReadLine() ?? "/api/resource";

    if (string.IsNullOrWhiteSpace(url))
        url = "/api/resource";

    string method = "GET";

    if (statusCode == 307 || statusCode == 308)
    {
        Console.Write("Enter HTTP Method (GET/POST/PUT/DELETE): ");
        method = Console.ReadLine()?.ToUpper() ?? "GET";
    }

    try
    {
        ApiResponse response =
            service.ProcessRequest(statusCode, url, method);

        service.DisplayResponse(response);
    }

    // Exception filters
    catch (UnauthorizedException ex) when (ex.StatusCode == 401)
    {
        DisplayException(ex);
    }
    catch (TooManyRequestsException ex) when (ex.StatusCode == 429)
    {
        DisplayException(ex);
    }
    catch (ServiceUnavailableException ex) when (ex.StatusCode == 503)
    {
        DisplayException(ex);
    }
    catch (GatewayTimeoutException ex) when (ex.StatusCode == 504)
    {
        DisplayException(ex);
    }

    // Specific redirection exceptions
    catch (MovedPermanentlyException ex)
    {
        DisplayRedirect(ex);
    }
    catch (FoundRedirectException ex)
    {
        DisplayRedirect(ex);
    }
    catch (SeeOtherException ex)
    {
        DisplayRedirect(ex);
    }
    catch (TemporaryRedirectException ex)
    {
        DisplayRedirect(ex);
    }
    catch (PermanentRedirectException ex)
    {
        DisplayRedirect(ex);
    }

    // General redirection exception
    catch (RedirectionException ex)
    {
        DisplayRedirect(ex);
    }

    // Specific client exceptions
    catch (BadRequestException ex)
    {
        DisplayException(ex);
    }
    catch (ForbiddenException ex)
    {
        DisplayException(ex);
    }
    catch (NotFoundException ex)
    {
        DisplayException(ex);
    }
    catch (MethodNotAllowedException ex)
    {
        DisplayException(ex);
    }
    catch (RequestTimeoutException ex)
    {
        DisplayException(ex);
    }
    catch (ConflictException ex)
    {
        DisplayException(ex);
    }
    catch (UnprocessableContentException ex)
    {
        DisplayException(ex);
    }

    // General client exception
    catch (ClientErrorException ex)
    {
        DisplayException(ex);
    }

    // Specific server exceptions
    catch (InternalServerErrorException ex)
    {
        DisplayException(ex);
    }
    catch (HttpResponseHandler.Exceptions.ServerErrors.NotImplementedException ex)
    {
        DisplayException(ex);
    }
    catch (BadGatewayException ex)
    {
        DisplayException(ex);
    }

    // General server exception
    catch (ServerErrorException ex)
    {
        DisplayException(ex);
    }

    // Base custom exception
    catch (HttpResponseException ex)
    {
        DisplayException(ex);
    }

    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine($"Unsupported status code: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Unexpected error: {ex.Message}");
    }
    finally
    {
        var currentStats = service.GetResponseStatistics();

        Console.WriteLine("\nRequest execution completed.");
        Console.WriteLine($"Execution Timestamp: {DateTime.Now}");
        Console.WriteLine($"Total Processed Requests: {currentStats.TotalRequests}");
    }
}

static void DisplayException(HttpResponseException ex)
{
    Console.WriteLine("\n========================================");
    Console.WriteLine("          HTTP ERROR RESPONSE");
    Console.WriteLine("========================================");

    Console.WriteLine($"Request URL : {ex.RequestUrl}");
    Console.WriteLine($"Status Code : {ex.StatusCode}");
    Console.WriteLine($"Status Name : {ex.StatusName}");
    Console.WriteLine($"Exception   : {ex.GetType().Name}");
    Console.WriteLine($"Message     : {ex.Message}");
    Console.WriteLine($"Timestamp   : {ex.Timestamp}");
}

static void DisplayRedirect(RedirectionException ex)
{
    Console.WriteLine("\n========================================");
    Console.WriteLine("          REDIRECTION RESPONSE");
    Console.WriteLine("========================================");

    Console.WriteLine($"Request URL  : {ex.RequestUrl}");
    Console.WriteLine($"Status Code  : {ex.StatusCode}");
    Console.WriteLine($"Status Name  : {ex.StatusName}");
    Console.WriteLine($"Redirect URL : {ex.RedirectUrl}");
    Console.WriteLine($"Message      : {ex.Message}");
}
