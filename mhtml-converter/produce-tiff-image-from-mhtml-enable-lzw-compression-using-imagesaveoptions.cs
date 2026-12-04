// Produce a TIFF image from MHTML and enable LZW compression via ImageSaveOptions.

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
            // Input MHTML file path
            string inputPath = "input.mhtml";
            // Output TIFF file path
            string outputPath = "output.tiff";

            // Ensure the input file exists (create a minimal sample if not)
            if (!File.Exists(inputPath))
            {
                // Create a simple MHTML file with minimal content
                string sampleMhtml = "From: <saved by Aspose.HTML>\r\n" +
                                     "Subject: Sample MHTML\r\n" +
                                     "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n" +
                                     "------=_NextPart_000_0000\r\n" +
                                     "Content-Type: text/html; charset=\"utf-8\"\r\n\r\n" +
                                     "<html><body><h1>Hello, TIFF!</h1></body></html>\r\n" +
                                     "------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, sampleMhtml);
            }

            // Open the source MHTML as a stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure image save options for TIFF
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);
                // Enable LZW compression if supported
                options.Compression = Compression.LZW;

                // Convert MHTML to TIFF
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine($"MHTML has been successfully converted to TIFF at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}