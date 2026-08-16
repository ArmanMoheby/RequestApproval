using System.Net;
using Psm.Core.Response;

namespace RequestApproval.Api.Extensions;

internal static class HttpContextExtensions
{
    public static Task WriteToResponseAsync(this HttpContext context, string message,
        HttpStatusCode statusCode = HttpStatusCode.InternalServerError,
        Dictionary<string, string[]>? validationErrors = null)
    {
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        return context.Response.WriteAsJsonAsync(new ApiResponse
        {
            StatusCode = (int)statusCode,
            Message = message,
            Succeeded = false,
            Errors = validationErrors
        });
    }
}