namespace Northwind.Mvc.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseNorthwindLocalization(this 
        WebApplication app)
    {
        string[] cultures = ["en-US", "en-GB", "fr", "fr-FR"];
        RequestLocalizationOptions localizationOptions = new();
        // cultures[0] will be "en-US"
        localizationOptions.SetDefaultCulture(cultures[0])
            // Set globalization of data formats like dates and currencies.
            .AddSupportedCultures(cultures)
            // Set localization of user interface text.
            .AddSupportedUICultures(cultures);
        app.UseRequestLocalization(localizationOptions);
        return app;
    }
}