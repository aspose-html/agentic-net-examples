// Set IUserAgentService.UserStyleSheet to CSS text read from supplied custom.css, load styled.html with that Configuration, and set resolution 200 DPI, convert to PNG, and save styled200.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string cssPath = "custom.css";
            string htmlPath = "styled.html";
            string outputPath = "styled200.png";

            // Create sample files if they do not exist
            if (!System.IO.File.Exists(cssPath))
            {
                System.IO.File.WriteAllText(cssPath, "body { background: #f0f0f0; }");
            }
            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head></head><body><h1>Hello</h1></body></html>");
            }

            // Read CSS content
            string cssContent = System.IO.File.ReadAllText(cssPath);

            // Configure user agent with custom stylesheet
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)config.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgent.UserStyleSheet = cssContent;

            // Load HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config);

            // Set image conversion options (200 DPI)
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Convert to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}