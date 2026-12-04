// Combine UserStyleSheet, CharSet, FontsSettings, and sandbox Scripts, load full.html, convert to PNG, save fullRestricted.png.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            // Create configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Get user agent service
            Aspose.Html.Services.IUserAgentService userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));

            // Set user style sheet
            userAgentService.UserStyleSheet = "body { background: #f0f0f0; }";

            // Set character set
            userAgentService.CharSet = "utf-8";

            // Set fonts lookup folder
            userAgentService.FontsSettings.SetFontsLookupFolder("fonts", true);

            // Restrict sandbox to Scripts only
            configuration.Security = Aspose.Html.Sandbox.Scripts;

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("full.html", configuration);

            // Prepare image save options for PNG
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Convert to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, "fullRestricted.png");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}