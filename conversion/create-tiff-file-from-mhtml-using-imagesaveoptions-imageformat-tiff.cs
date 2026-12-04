// Create a TIFF file from MHTML using ImageSaveOptions set to ImageFormat.Tiff, saving result.tiff.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.mhtml";
            string outputPath = "result.tiff";

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string mhtmlContent = 
                    "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n" +
                    "------=_NextPart_000_0000\r\n" +
                    "Content-Type: text/html; charset=\"utf-8\"\r\n\r\n" +
                    "<html><body><h1>Hello MHTML</h1></body></html>\r\n" +
                    "------=_NextPart_000_0000--";
                File.WriteAllText(sourcePath, mhtmlContent);
            }

            // Open the MHTML file as a stream
            using (Stream stream = File.OpenRead(sourcePath))
            {
                // Set image save options to TIFF format
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);

                // Convert MHTML to TIFF
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully. TIFF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}