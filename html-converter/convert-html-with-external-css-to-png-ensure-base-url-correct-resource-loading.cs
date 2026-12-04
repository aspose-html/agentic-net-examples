// Convert HTML containing external CSS files to PNG while ensuring base URL is set for correct resource loading.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input folder
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "input");
            Directory.CreateDirectory(inputFolder);

            // Write external CSS file
            string cssPath = Path.Combine(inputFolder, "style.css");
            File.WriteAllText(cssPath, "h1 { color: red; }");

            // HTML content referencing the external CSS
            string htmlContent = "<html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";

            // Base URL pointing to the input folder
            string baseUri = new Uri(inputFolder + Path.DirectorySeparatorChar).AbsoluteUri;

            // Create HTMLDocument with content and base URL
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Configure image save options for PNG
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Output PNG path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.png");

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. PNG saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}