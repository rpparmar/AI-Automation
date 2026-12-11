namespace dotnetbackendsql.WebApi.Constants;

/// <summary>
/// Centralizes HTTP, CORS, JWT, security header, and problem-details constants for the WebApi layer.
/// </summary>
public static class WebApiConstants
{
    #region Fields & Constants

    /// <summary>
    /// Named CORS policy identifier registered in the pipeline.
    /// </summary>
    public const string CorsPolicyName = "DefaultCorsPolicy";

    /// <summary>
    /// Wildcard origin sentinel disallowed by strict CORS configuration.
    /// </summary>
    public const string WildcardOrigin = "*";

    /// <summary>
    /// OpenAPI security scheme identifier for JWT Bearer authentication.
    /// </summary>
    public const string BearerSchemeName = "Bearer";

    /// <summary>
    /// OpenAPI document version identifier.
    /// </summary>
    public const string OpenApiVersion = "v1";

    /// <summary>
    /// OpenAPI document title.
    /// </summary>
    public const string OpenApiTitle = "dotnetbackendsql API";

    /// <summary>
    /// OpenAPI Bearer security scheme description.
    /// </summary>
    public const string BearerSecurityDescription = "Enter a valid JWT bearer token.";

    /// <summary>
    /// Content type used for RFC 7807 problem-details responses.
    /// </summary>
    public const string ProblemJsonContentType = "application/problem+json";

    /// <summary>
    /// HTTP header controlling MIME sniffing protection.
    /// </summary>
    public const string XContentTypeOptionsHeader = "X-Content-Type-Options";

    /// <summary>
    /// Value disabling browser MIME sniffing.
    /// </summary>
    public const string XContentTypeOptionsNoSniff = "nosniff";

    /// <summary>
    /// HTTP header controlling frame embedding protection.
    /// </summary>
    public const string XFrameOptionsHeader = "X-Frame-Options";

    /// <summary>
    /// Value denying page framing.
    /// </summary>
    public const string XFrameOptionsDeny = "DENY";

    /// <summary>
    /// Cache-Control header value preventing storage of sensitive auth responses.
    /// </summary>
    public const string NoStoreCacheControl = "no-store, no-cache";

    /// <summary>
    /// Pragma header value for HTTP/1.0 no-cache compatibility.
    /// </summary>
    public const string NoCachePragma = "no-cache";

    /// <summary>
    /// ProblemDetails extension key for the request trace identifier.
    /// </summary>
    public const string TraceIdExtensionKey = "traceId";

    /// <summary>
    /// ProblemDetails extension key for machine-readable authentication error codes.
    /// </summary>
    public const string ErrorCodeExtensionKey = "errorCode";

    /// <summary>
    /// Error code returned when an authentication challenge occurs without a presented token.
    /// </summary>
    public const string MissingTokenErrorCode = "missing_token";

    /// <summary>
    /// Error code returned when a presented JWT has expired.
    /// </summary>
    public const string TokenExpiredErrorCode = "token_expired";

    /// <summary>
    /// Error code returned when a presented JWT fails validation.
    /// </summary>
    public const string InvalidTokenErrorCode = "invalid_token";

    /// <summary>
    /// ProblemDetails title for unauthorized responses.
    /// </summary>
    public const string UnauthorizedTitle = "Unauthorized";

    /// <summary>
    /// ProblemDetails detail for missing bearer tokens.
    /// </summary>
    public const string MissingTokenDetail = "Authentication credentials were not provided.";

    /// <summary>
    /// ProblemDetails detail for expired bearer tokens.
    /// </summary>
    public const string TokenExpiredDetail = "The authentication token has expired.";

    /// <summary>
    /// ProblemDetails detail for invalid bearer tokens.
    /// </summary>
    public const string InvalidTokenDetail = "The authentication token is invalid.";

    /// <summary>
    /// ProblemDetails title for resource not found responses.
    /// </summary>
    public const string NotFoundTitle = "Resource Not Found";

    /// <summary>
    /// ProblemDetails title for domain validation failures.
    /// </summary>
    public const string BadRequestTitle = "Bad Request";

    /// <summary>
    /// ProblemDetails title for unhandled server faults.
    /// </summary>
    public const string InternalServerErrorTitle = "Internal Server Error";

    /// <summary>
    /// Safe generic detail returned for unhandled exceptions outside Development.
    /// </summary>
    public const string GenericServerErrorDetail = "An unexpected error occurred while processing the request.";

    /// <summary>
    /// Startup exception message when CORS allowed origins are missing.
    /// </summary>
    public const string CorsOriginsRequiredMessage = "Cors:AllowedOrigins must contain at least one explicit origin.";

    /// <summary>
    /// Startup exception message when CORS allowed origins contain a wildcard.
    /// </summary>
    public const string CorsWildcardNotAllowedMessage = "Cors:AllowedOrigins cannot contain wildcard '*'.";

    /// <summary>
    /// Startup exception message when JWT signing key configuration is missing.
    /// </summary>
    public const string JwtKeyMissingMessage = "Jwt:Key must be configured.";

    /// <summary>
    /// Startup exception message when JWT issuer configuration is missing.
    /// </summary>
    public const string JwtIssuerMissingMessage = "Jwt:Issuer must be configured.";

    /// <summary>
    /// Startup exception message when JWT audience configuration is missing.
    /// </summary>
    public const string JwtAudienceMissingMessage = "Jwt:Audience must be configured.";

    /// <summary>
    /// Structured log template for handled domain or not-found warnings.
    /// </summary>
    public const string ClientErrorLogTemplate = "Request {RequestPath} failed with client error (TraceId: {TraceId}).";

    /// <summary>
    /// Structured log template for unhandled server errors.
    /// </summary>
    public const string UnhandledErrorLogTemplate = "Unhandled exception processing request {RequestPath} (TraceId: {TraceId}).";

    #endregion
}
