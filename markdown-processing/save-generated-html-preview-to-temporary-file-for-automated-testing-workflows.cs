// Save the generated HTML preview to a temporary file for automated testing workflows.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            // Create a temporary file path for the preview image
            string tempPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".png");

            // Sample HTML content to render
            string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1><p>This is a preview.</p></body></html>";

            // Configure Aspose.HTML to allow script execution (if any)
            var config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts;

            // Load the HTML content into a document (inline HTML requires a base URI)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank", config);

            // Set up image save options (PNG format)
            var imageOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert the HTML document to an image and save to the temporary file
            Aspose.Html.Converters.Converter.ConvertHTML(document, imageOptions, tempPath);

            Console.WriteLine("HTML preview saved to temporary file: " + tempPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("An error occurred: " + ex.Message);
        }
    }
}