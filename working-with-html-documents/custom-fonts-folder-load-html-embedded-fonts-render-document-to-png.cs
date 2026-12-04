// Specify a custom fonts folder, load HTML with embedded fonts, and render the document to PNG.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string currentDir = Directory.GetCurrentDirectory();
            string fontsFolder = Path.Combine(currentDir, "fonts");
            string htmlPath = Path.Combine(currentDir, "sample.html");
            string outputPath = Path.Combine(currentDir, "output.png");

            // Ensure fonts folder exists
            Directory.CreateDirectory(fontsFolder);

            // Create a minimal HTML file that uses a custom font (font file should be placed in the fonts folder)
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head>
    <style>
        @font-face {
            font-family: 'CustomFont';
            src: url('fonts/CustomFont.ttf');
        }
        body {
            font-family: 'CustomFont', sans-serif;
            font-size: 24px;
            margin: 40px;
        }
    </style>
</head>
<body>
    <p>Hello, Aspose.HTML with custom fonts!</p>
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Configure Aspose.HTML to use the custom fonts folder
            var configuration = new Aspose.Html.Configuration();
            var userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder, true);

            // Load the HTML document with the configuration
            var document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Set image save options for PNG output
            var options = new Aspose.Html.Saving.ImageSaveOptions();
            options.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}