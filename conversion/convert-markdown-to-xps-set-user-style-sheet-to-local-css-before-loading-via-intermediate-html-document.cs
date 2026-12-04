// Convert a Markdown file to an XPS with IUserAgentService.UserStyleSheet set to supplied local CSS text before loading for styling through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string markdownPath = "sample.md";
            string cssPath = "style.css";
            string outputDirectory = "output";
            string outputPath = Path.Combine(outputDirectory, "result.xps");

            // Ensure output directory exists
            if (!Directory.Exists(outputDirectory))
                Directory.CreateDirectory(outputDirectory);

            // Create sample markdown file if it does not exist
            if (!File.Exists(markdownPath))
            {
                File.WriteAllText(markdownPath, "# Sample Title\n\nThis is a **markdown** document.");
            }

            // Create sample CSS file if it does not exist
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { font-family: Arial; color: #333333; }");
            }

            // Load CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Configure user agent with custom stylesheet
            var configuration = new Aspose.Html.Configuration();
            var userAgent = configuration.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgent.UserStyleSheet = cssContent;

            // Convert Markdown to HTMLDocument using the configuration
            using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath, configuration))
            {
                // Set XPS save options
                var options = new Aspose.Html.Saving.XpsSaveOptions();

                // Convert HTMLDocument to XPS
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }

            Console.WriteLine("Conversion completed. XPS saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}