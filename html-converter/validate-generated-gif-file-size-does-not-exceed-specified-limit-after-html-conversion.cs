// Validate that generated GIF file size does not exceed a specified limit after HTML conversion.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML and output GIF paths
            string htmlPath = "sample.html";
            string outputPath = "output.gif";
            long maxSizeBytes = 50000; // Example limit: 50 KB

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                System.IO.File.WriteAllText(htmlPath, htmlContent);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Set up image save options for GIF format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

            // Convert HTML to GIF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            // Check the generated file size
            long fileSize = new System.IO.FileInfo(outputPath).Length;

            if (fileSize > maxSizeBytes)
            {
                System.Console.WriteLine($"Generated GIF size {fileSize} bytes exceeds the limit of {maxSizeBytes} bytes.");
            }
            else
            {
                System.Console.WriteLine($"Generated GIF size {fileSize} bytes is within the limit of {maxSizeBytes} bytes.");
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}