namespace dotnetbackendsql.WebApi.Middleware;

/// <summary>
/// Intercepts unhandled exceptions across the HTTP pipeline and writes RFC 7807 ProblemDetails responses.
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    /// <summary>
    /// Initializes a new instance of <see cref="ExceptionHandlingMiddleware"/>.
    /// </summary>
    /// <param name="next">The next middleware delegate in the pipeline.</param>
    /// <param name="logger">The structured logger for exception reporting.</param>
    /// <param name="environment">The hosting environment used to guard sensitive error details.</param>
    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _environment = environment ?? throw new ArgumentNullException(nameof(environment));
    }

    #region Public Methods

    /// <summary>
    /// Invokes the downstream pipeline and handles any thrown exceptions uniformly.
    /// </summary>
    /// <param name="context">The current HTTP request context.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        try
        {
            await _next(context);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    #endregion

    #region Private Helpers

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
        var requestPath = context.Request.Path.ToString();

        var (statusCode, title, detail) = exception switch
        {
            NotFoundException notFound => ((int)HttpStatusCode.NotFound, WebApiConstants.NotFoundTitle, notFound.Message),
            DomainException domain => ((int)HttpStatusCode.BadRequest, WebApiConstants.BadRequestTitle, domain.Message),
            _ => (
                (int)HttpStatusCode.InternalServerError,
                WebApiConstants.InternalServerErrorTitle,
                _environment.IsDevelopment() ? exception.Message : WebApiConstants.GenericServerErrorDetail)
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, WebApiConstants.UnhandledErrorLogTemplate, requestPath, traceId);
        }
        else
        {
            _logger.LogWarning(exception, WebApiConstants.ClientErrorLogTemplate, requestPath, traceId);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = requestPath
        };

        problemDetails.Extensions[WebApiConstants.TraceIdExtensionKey] = traceId;

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = WebApiConstants.ProblemJsonContentType;

        await context.Response.WriteAsJsonAsync(problemDetails);
    }

    #endregion
}

/// <summary>
/// Extension methods for registering <see cref="ExceptionHandlingMiddleware"/> in the HTTP request pipeline.
/// </summary>
public static class ExceptionHandlingMiddlewareExtensions
{
    #region Public Methods

    /// <summary>
    /// Adds global exception-to-ProblemDetails middleware to the application pipeline.
    /// </summary>
    /// <param name="app">The application builder.</param>
    /// <returns>The updated <see cref="IApplicationBuilder"/> for chaining.</returns>
    public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder app)
    {
        ArgumentNullException.ThrowIfNull(app);
        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }

    #endregion
}
