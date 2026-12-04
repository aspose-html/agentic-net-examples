// Configure custom fonts folder, load HTML using @font-face rules, and verify fonts render correctly.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare custom fonts folder (ensure it exists)
            string fontsFolder = Path.Combine(Directory.GetCurrentDirectory(), "CustomFonts");
            Directory.CreateDirectory(fontsFolder);
            // (Optional) place your .ttf/.otf files into the folder manually.

            // Configure Aspose.HTML to use the custom fonts folder
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder, true);

            // Sample HTML that uses @font-face to reference a font in the custom folder
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head>
<style>
@font-face {
    font-family: 'CustomFont';
    src: url('CustomFont.ttf');
}
body { font-family: 'CustomFont'; font-size: 48px; }
</style>
</head>
<body>
Hello, custom font!
</body>
</html>";

            // Write HTML to a temporary file
            string htmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document using the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Set up image conversion options (PNG)
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Convert HTML to image
            string outputImagePath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputImagePath);

            Console.WriteLine("Conversion completed. Image saved to: " + outputImagePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}