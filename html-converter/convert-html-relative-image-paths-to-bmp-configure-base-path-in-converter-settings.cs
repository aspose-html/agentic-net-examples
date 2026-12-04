// Convert HTML containing relative image paths to BMP by configuring the base path in Converter settings.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "input.html";
            string outputPath = "output.bmp";

            // Create a minimal HTML file with a relative image path if it doesn't exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><img src=\"images/sample.png\" /></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Read HTML content
            string htmlContent = File.ReadAllText(inputPath);

            // Determine base URI (directory of the input file)
            string baseDirectory = Path.GetDirectoryName(Path.GetFullPath(inputPath));
            string baseUri = new Uri(baseDirectory + Path.DirectorySeparatorChar).AbsoluteUri;

            // Load HTML document with base URI to resolve relative image paths
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Configure image save options for BMP format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

            // Convert HTML to BMP image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}