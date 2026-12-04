// Set IUserAgentService.UserStyleSheet to CSS text, load document.html with that Configuration, and convert to XPS, and save styled.xps.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Define file paths
                string htmlPath = "document.html";
                string cssPath = "style.css";
                string outputPath = "styled.xps";

                // Create sample files if they don't exist
                if (!System.IO.File.Exists(htmlPath))
                {
                    System.IO.File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
                }
                if (!System.IO.File.Exists(cssPath))
                {
                    System.IO.File.WriteAllText(cssPath, "h1 { color: red; }");
                }

                // Read CSS content
                string cssContent = System.IO.File.ReadAllText(cssPath);

                // Create configuration
                Aspose.Html.Configuration config = new Aspose.Html.Configuration();

                // Get user agent service and set stylesheet
                Aspose.Html.Services.IUserAgentService userAgent = config.GetService<Aspose.Html.Services.IUserAgentService>();
                userAgent.UserStyleSheet = cssContent;

                // Load HTML document with configuration
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config);

                // Prepare XPS save options
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

                // Convert to XPS
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

                System.Console.WriteLine("Conversion completed successfully. Output: " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}