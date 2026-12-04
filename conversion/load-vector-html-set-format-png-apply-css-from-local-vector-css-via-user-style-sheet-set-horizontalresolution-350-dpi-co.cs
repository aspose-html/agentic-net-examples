// Load vector.html using HTMLDocument, set format to PNG, apply CSS text read from supplied local vector.css through IUserAgentService.UserStyleSheet before loading, set HorizontalResolution to 350 DPI, convert and save vector_350.png.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string htmlPath = "vector.html";
            string cssPath = "vector.css";
            string outputPath = "vector_350.png";

            // Read CSS content
            string cssContent = System.IO.File.ReadAllText(cssPath);

            // Create configuration and set user style sheet
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.UserStyleSheet = cssContent;

            // Load HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Configure image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.HorizontalResolution = 350;
            options.VerticalResolution = 350;

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}