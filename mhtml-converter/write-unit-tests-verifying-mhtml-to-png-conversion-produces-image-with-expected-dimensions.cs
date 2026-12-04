// Write unit tests verifying that MHTML to PNG conversion produces an image with expected dimensions.

using System;
using System.IO;
using System.Drawing;

namespace AsposeHtmlMhtmlToPngTest
{
    class Program
    {
        static void Main()
        {
            try
            {
                TestMhtmlToPngConversion();
                Console.WriteLine("All tests passed.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        static void TestMhtmlToPngConversion()
        {
            // Define paths
            string inputPath = Path.Combine(Path.GetTempPath(), "sample.mhtml");
            string outputPath = Path.Combine(Path.GetTempPath(), "output.png");

            // Create a minimal MHTML file
            string mhtmlContent = @"From: <saved by WebKit>
Subject: 
Date: Thu, 1 Jan 1970 00:00:00 +0000
MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""; type=""text/html""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""
Content-Transfer-Encoding: quoted-printable

<html><body><h1>Hello MHTML</h1></body></html>

------=_NextPart_000_0000--";
            File.WriteAllText(inputPath, mhtmlContent);

            // Prepare conversion options
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.UseAntialiasing = true;
            var pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromPixels(800),
                Aspose.Html.Drawing.Length.FromPixels(600));
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(pageSize);

            // Perform conversion
            using (Stream stream = File.OpenRead(inputPath))
            {
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            // Verify output image dimensions
            using (Image img = Image.FromFile(outputPath))
            {
                if (img.Width != 800 || img.Height != 600)
                {
                    throw new Exception($"Image dimensions mismatch. Expected 800x600, got {img.Width}x{img.Height}.");
                }
            }

            // Cleanup temporary files
            if (File.Exists(inputPath)) File.Delete(inputPath);
            if (File.Exists(outputPath)) File.Delete(outputPath);
        }
    }
}