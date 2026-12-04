// Use FontsSettings.SetFontsLookupFolder(path, true) to enable recursive lookup, then convert HTML to PNG with custom fonts.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare fonts folder and a dummy font file
            string fontsFolder = Path.Combine(Directory.GetCurrentDirectory(), "fonts");
            Directory.CreateDirectory(fontsFolder);
            string dummyFontPath = Path.Combine(fontsFolder, "customfont.ttf");
            if (!File.Exists(dummyFontPath))
            {
                File.WriteAllBytes(dummyFontPath, new byte[0]);
            }

            // Create sample HTML that uses the custom font
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
<style>
@font-face {
    font-family: 'CustomFont';
    src: url('customfont.ttf');
}
body {
    font-family: 'CustomFont';
    font-size: 24px;
}
</style>
</head>
<body>Hello, custom font!</body>
</html>";
            string htmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            File.WriteAllText(htmlPath, htmlContent);

            // Configure Aspose.HTML to lookup fonts recursively
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder, true);

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Set image save options for PNG format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert HTML to PNG
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}