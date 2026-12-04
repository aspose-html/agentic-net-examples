// Render HTML to XPS format with embedded fonts by registering custom font folder first.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare folders and file paths
            string currentDir = System.IO.Directory.GetCurrentDirectory();
            string outputDir = System.IO.Path.Combine(currentDir, "output");
            System.IO.Directory.CreateDirectory(outputDir);

            string fontsFolder = System.IO.Path.Combine(outputDir, "fonts");
            System.IO.Directory.CreateDirectory(fontsFolder);

            string htmlPath = System.IO.Path.Combine(outputDir, "sample.html");
            string xpsPath = System.IO.Path.Combine(outputDir, "output.xps");

            // Create a simple HTML that references a custom font (font file can be placed in the fonts folder)
            string htmlContent = "<!DOCTYPE html><html><head><style>@font-face{font-family:'CustomFont';src:url('fonts/CustomFont.ttf');}body{font-family:'CustomFont',sans-serif;}</style></head><body><h1>Hello, XPS with embedded fonts!</h1></body></html>";
            System.IO.File.WriteAllText(htmlPath, htmlContent);

            // Configure Aspose.HTML and register the custom fonts folder
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder, true);

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Set XPS save options
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

            // Convert HTML to XPS
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, xpsPath);

            Console.WriteLine("Conversion completed successfully: " + xpsPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}