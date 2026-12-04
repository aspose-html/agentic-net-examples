// Render supplied local HTML to BMP after configuring a supplied local font lookup folder through IUserAgentService.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Configure font lookup folder
            var configuration = new Aspose.Html.Configuration();
            var userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.FontsSettings.SetFontsLookupFolder("C:\\Fonts", true);

            // Load local HTML file
            var document = new Aspose.Html.HTMLDocument("sample.html", configuration);

            // Set image save options for BMP format
            var options = new Aspose.Html.Saving.ImageSaveOptions();
            options.Format = Aspose.Html.Rendering.Image.ImageFormat.Bmp;

            // Convert HTML to BMP image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, "output.bmp");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}