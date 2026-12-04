// Convert EPUB to TIFF applying a user‑defined CSS file via ImageSaveOptions to control rendering styles.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            string cssPath = "style.css";
            string outputPath = "output.tiff";

            // Ensure a CSS file exists
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { background-color: white; }");
            }

            // Read CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Open EPUB stream
            using (Stream stream = File.OpenRead(epubPath))
            {
                // Configure user agent with custom stylesheet
                var configuration = new Aspose.Html.Configuration();
                var userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
                userAgent.UserStyleSheet = cssContent;

                // Set image save options for TIFF
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);

                // Convert EPUB to TIFF
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, configuration, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}