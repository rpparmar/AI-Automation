namespace dotnetbackendsql.Application;

/// <summary>
/// Provides dependency injection registration extensions for the Application layer.
/// </summary>
public static class DependencyInjection
{
    #region Public Methods

    /// <summary>
    /// Registers application services and FluentValidation validators into the service container.
    /// </summary>
    /// <param name="services">The target service collection.</param>
    /// <returns>The updated <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddValidatorsFromAssemblyContaining<CreateSampleItemRequestValidator>(ServiceLifetime.Scoped);
        services.AddScoped<ISampleItemService, SampleItemService>();

        return services;
    }

    #endregion
}
