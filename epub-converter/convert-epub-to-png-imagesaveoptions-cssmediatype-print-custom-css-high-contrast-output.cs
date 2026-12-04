// Convert EPUB to PNG with ImageSaveOptions.CssMediaType set to 'print' and custom CSS for high‑contrast output.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path
            string inputPath = "sample.epub";
            // Output PNG file path
            string outputPath = "output.png";

            // Open EPUB file stream
            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                // Create configuration
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

                // Get user agent service to inject custom CSS
                Aspose.Html.Services.IUserAgentService userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
                userAgent.UserStyleSheet = "body { background: black !important; color: white !important; }";

                // Set up image save options for PNG with print media type
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

                // Convert EPUB to PNG
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, configuration, options, outputPath);
            }

            System.Console.WriteLine("EPUB successfully converted to PNG at: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}