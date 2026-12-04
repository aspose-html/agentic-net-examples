// Convert an HTML string to JPG using the JPG conversion workflow, specifying default quality.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // HTML content to convert
            string htmlContent = "<h1>Convert HTML to JPG File Format!</h1>";
            string baseUri = ".";

            // Create HTML document from the string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Set up image save options for JPEG
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            // Optional: set resolution (default values are used if omitted)
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;

            // Define output file path
            string outputPath = Path.Combine(Environment.CurrentDirectory, "output.jpg");

            // Convert HTML to JPEG and save to file
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"HTML has been successfully converted to JPEG at: {outputPath}");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}