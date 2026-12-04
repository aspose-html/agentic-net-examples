// Develop a unit test that verifies the image dimensions match expected values after MHTML to BMP conversion.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample MHTML file
            string inputPath = "sample.mhtml";
            string outputPath = "result.bmp";

            if (!File.Exists(inputPath))
            {
                string mhtmlContent = @"Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""
------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""

<html><body><h1>Test</h1></body></html>
------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, mhtmlContent);
            }

            // Open the source MHTML
            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                // Set image save options for BMP
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                options.UseAntialiasing = false;
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;

                // Convert MHTML to BMP
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            // Verify the dimensions of the generated BMP
            using (Image img = Image.FromFile(outputPath))
            {
                int expectedWidth = 800;   // default page width in pixels
                int expectedHeight = 600;  // default page height in pixels

                if (img.Width == expectedWidth && img.Height == expectedHeight)
                {
                    Console.WriteLine("Success: Image dimensions match expected values ({0}x{1}).", expectedWidth, expectedHeight);
                }
                else
                {
                    Console.WriteLine("Failure: Image dimensions ({0}x{1}) do not match expected ({2}x{3}).",
                        img.Width, img.Height, expectedWidth, expectedHeight);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}