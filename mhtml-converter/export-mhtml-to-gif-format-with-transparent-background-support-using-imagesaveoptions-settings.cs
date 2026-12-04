// Export MHTML to GIF format with transparent background support using ImageSaveOptions settings.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input MHTML file path and output GIF path
            string mhtmlPath = "sample.mhtml";
            string outputPath = "output.gif";

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(mhtmlPath))
            {
                string mhtmlContent = "From: <saved by Aspose.Html>\r\n" +
                                      "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n" +
                                      "------=_NextPart_000_0000\r\n" +
                                      "Content-Type: text/html; charset=\"utf-8\"\r\n\r\n" +
                                      "<html><body><h1>Hello MHTML</h1></body></html>\r\n" +
                                      "------=_NextPart_000_0000--";
                File.WriteAllText(mhtmlPath, mhtmlContent);
            }

            // Open the source MHTML as a stream
            using (Stream stream = File.OpenRead(mhtmlPath))
            {
                // Configure image save options for GIF with transparent background
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
                options.BackgroundColor = Color.Transparent;

                // Convert MHTML to GIF
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("MHTML has been successfully converted to GIF: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}