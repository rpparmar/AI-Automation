namespace dotnetbackendsql.WebApi.Security;

/// <summary>
/// Formats JWT authentication challenge failures as RFC 7807 ProblemDetails responses without leaking internals.
/// </summary>
public static class JwtBearerChallengeHandler
{
    #region Public Methods

    /// <summary>
    /// Handles a JWT Bearer authentication challenge by writing a standardized 401 ProblemDetails payload.
    /// </summary>
    /// <param name="context">The JWT Bearer challenge context.</param>
    public static async Task HandleChallengeAsync(JwtBearerChallengeContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        context.HandleResponse();

        var (errorCode, detail) = ResolveFailureDetails(context);
        var traceId = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;

        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = WebApiConstants.ProblemJsonContentType;
        context.Response.Headers.CacheControl = WebApiConstants.NoStoreCacheControl;
        context.Response.Headers.Pragma = WebApiConstants.NoCachePragma;

        if (!context.Response.Headers.ContainsKey("WWW-Authenticate"))
        {
            var challenge = string.IsNullOrWhiteSpace(errorCode)
                ? WebApiConstants.BearerSchemeName
                : $"{WebApiConstants.BearerSchemeName} error=\"{errorCode}\"";
            context.Response.Headers.WWWAuthenticate = challenge;
        }

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = WebApiConstants.UnauthorizedTitle,
            Detail = detail,
            Instance = context.Request.Path
        };

        problemDetails.Extensions[WebApiConstants.TraceIdExtensionKey] = traceId;
        problemDetails.Extensions[WebApiConstants.ErrorCodeExtensionKey] = errorCode;

        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    #endregion

    #region Private Helpers

    private static (string ErrorCode, string Detail) ResolveFailureDetails(JwtBearerChallengeContext context)
    {
        if (context.AuthenticateFailure is SecurityTokenExpiredException)
        {
            return (WebApiConstants.TokenExpiredErrorCode, WebApiConstants.TokenExpiredDetail);
        }

        if (context.AuthenticateFailure is null && !HasPresentedToken(context))
        {
            return (WebApiConstants.MissingTokenErrorCode, WebApiConstants.MissingTokenDetail);
        }

        return (WebApiConstants.InvalidTokenErrorCode, WebApiConstants.InvalidTokenDetail);
    }

    private static bool HasPresentedToken(JwtBearerChallengeContext context)
    {
        if (!string.IsNullOrWhiteSpace(context.Request.Headers.Authorization))
        {
            return true;
        }

        var jwtOptions = context.HttpContext.RequestServices.GetService<IOptions<JwtOptions>>()?.Value;
        var cookieName = jwtOptions?.AccessTokenCookieName;

        return !string.IsNullOrWhiteSpace(cookieName)
            && context.Request.Cookies.TryGetValue(cookieName, out var cookieToken)
            && !string.IsNullOrWhiteSpace(cookieToken);
    }

    #endregion
}
