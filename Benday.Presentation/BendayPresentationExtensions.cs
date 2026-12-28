using Microsoft.Extensions.DependencyInjection;

namespace Benday.Presentation;

/// <summary>
/// Sets up Benday.Presentation in a .NET MAUI app.
/// </summary>
public static class BendayPresentationExtensions
{
    /// <summary>
    /// Loads the Benday.Presentation theme, field styles and value converters into the
    /// application's resources when the application is created. Call it after
    /// <c>UseMauiApp&lt;App&gt;()</c>:
    /// <code>builder.UseMauiApp&lt;App&gt;().UseBendayPresentation();</code>
    /// </summary>
    /// <param name="builder">The app builder</param>
    /// <param name="configure">Optional. Chooses the theme to start with.</param>
    public static MauiAppBuilder UseBendayPresentation(
        this MauiAppBuilder builder, Action<BendayPresentationOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);

        var options = new BendayPresentationOptions();

        configure?.Invoke(options);

        if (options.Theme == null)
        {
            throw new InvalidOperationException("BendayPresentationOptions.Theme cannot be null.");
        }

        var registration = builder.Services.LastOrDefault(x => x.ServiceType == typeof(IApplication));

        if (registration == null)
        {
            throw new InvalidOperationException(
                "UseBendayPresentation() has to be called after UseMauiApp<TApp>().");
        }

        // Wrap the application's registration, so that the theme goes in as soon as the
        // application exists and before it creates its first page.
        builder.Services.Remove(registration);

        builder.Services.AddSingleton(typeof(IApplication), services =>
        {
            var application = Create(registration, services);

            if (application is Application mauiApplication)
            {
                BendayTheme.Start(mauiApplication, options.Theme);
            }

            return application;
        });

        return builder;
    }

    private static object Create(ServiceDescriptor registration, IServiceProvider services)
    {
        if (registration.ImplementationInstance != null)
        {
            return registration.ImplementationInstance;
        }

        if (registration.ImplementationFactory != null)
        {
            return registration.ImplementationFactory(services);
        }

        return ActivatorUtilities.CreateInstance(services, registration.ImplementationType!);
    }
}
