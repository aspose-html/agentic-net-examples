// Set IUserAgentService.UserStyleSheet to CSS text read from supplied template.css, load template.html with that Configuration, and set the size of PageSetup.AnyPage, set BackgroundColor to LightGoldenrodYellow, convert and write golden_rod.xps.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string documentPath = "template.html";
            string cssPath = "template.css";
            string outputPath = "golden_rod.xps";

            // Create minimal sample files if they do not exist
            if (!System.IO.File.Exists(documentPath))
            {
                System.IO.File.WriteAllText(documentPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }
            if (!System.IO.File.Exists(cssPath))
            {
                System.IO.File.WriteAllText(cssPath, "body { font-family: Arial; }");
            }

            // Read CSS content
            string cssContent = System.IO.File.ReadAllText(cssPath);

            // Configure user agent service with the CSS stylesheet
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(
                typeof(Aspose.Html.Services.IUserAgentService));
            userAgent.UserStyleSheet = cssContent;

            // Load HTML document using the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath, configuration);

            // Set XPS save options
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            options.BackgroundColor = System.Drawing.Color.LightGoldenrodYellow;
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8),
                    Aspose.Html.Drawing.Length.FromInches(11)),
                new Aspose.Html.Drawing.Margin(0, 0, 0, 0));

            // Convert HTML to XPS
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            Console.WriteLine("Conversion completed successfully. Output file: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}