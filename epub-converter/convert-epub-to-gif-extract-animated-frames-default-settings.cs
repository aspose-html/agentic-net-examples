// Convert an EPUB file to GIF image extracting animated frames if present using default settings.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path (replace with an existing file path as needed)
            string inputPath = "sample.epub";
            // Output GIF file path
            string outputPath = "output.gif";

            // Open the EPUB file for reading
            System.IO.FileStream epubStream = System.IO.File.OpenRead(inputPath);

            // Set image save options for GIF format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

            // Convert EPUB to GIF (animated frames are extracted by default)
            Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);

            // Clean up
            epubStream.Close();

            Console.WriteLine("Conversion completed successfully. GIF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}