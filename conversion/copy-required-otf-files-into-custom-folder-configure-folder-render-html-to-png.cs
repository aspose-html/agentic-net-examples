// Copy required .otf files into a custom folder, configure the folder, and render HTML to PNG.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define custom fonts folder
            string customFontsFolder = Path.Combine(Directory.GetCurrentDirectory(), "CustomFonts");
            Directory.CreateDirectory(customFontsFolder);

            // Define source fonts folder (populate with .otf files if needed)
            string sourceFontsFolder = Path.Combine(Directory.GetCurrentDirectory(), "SourceFonts");
            if (Directory.Exists(sourceFontsFolder))
            {
                foreach (string fontFile in Directory.GetFiles(sourceFontsFolder, "*.otf"))
                {
                    string destFile = Path.Combine(customFontsFolder, Path.GetFileName(fontFile));
                    File.Copy(fontFile, destFile, true);
                }
            }

            // Configure Aspose.Html to use the custom fonts folder
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.FontsSettings.SetFontsLookupFolder(customFontsFolder, true);

            // Create a simple HTML file that references a custom font
            string htmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
<style>
@font-face {
    font-family: 'CustomFont';
    src: url('CustomFont.otf') format('opentype');
}
body {
    font-family: 'CustomFont';
    font-size: 24px;
}
</style>
</head>
<body>
Hello, world with custom font!
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Set image save options for PNG format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Define output PNG path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("HTML has been rendered to PNG successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}