// Convert HTML to TIFF using a temporary file for intermediate storage and delete the file after conversion.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, TIFF!</h1></body></html>";

            // Create a temporary file and write the HTML content to it
            string tempPath = System.IO.Path.GetTempFileName();
            System.IO.File.WriteAllText(tempPath, htmlContent);

            // Load the HTML document from the temporary file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(tempPath);

            // Set up image save options for TIFF format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);

            // Define the output TIFF file path
            string outputPath = "output.tiff";

            // Convert HTML to TIFF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            // Delete the temporary file
            System.IO.File.Delete(tempPath);

            System.Console.WriteLine("Conversion completed. Output saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}