namespace dotnetbackendsql.Infrastructure;

/// <summary>
/// Provides dependency injection registration extensions for the Infrastructure layer.
/// </summary>
public static class DependencyInjection
{
    #region Public Methods

    /// <summary>
    /// Registers SQL Server EF Core, Dapper connection factory, and hybrid repository services.
    /// </summary>
    /// <param name="services">The target service collection.</param>
    /// <param name="configuration">The application configuration providing connection strings.</param>
    /// <returns>The updated <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var connectionString = configuration.GetConnectionString(SampleItemPersistenceConstants.DefaultConnectionName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(SampleItemPersistenceConstants.MissingConnectionStringMessage);
        }

        services.Configure<ConnectionStringsOptions>(configuration.GetSection(ConnectionStringsOptions.SectionName));

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();
        services.AddScoped<ISampleItemRepository, SampleItemRepository>();

        return services;
    }

    #endregion
}
