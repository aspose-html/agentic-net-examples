// Generate a GIF from an MHTML source by applying ImageSaveOptions with ImageFormat.Gif, outputting output.gif.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal MHTML file
            string mhtmlPath = "sample.mhtml";
            string mhtmlContent = @"MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000_01D4C8E0.5A6B2F90""

------=_NextPart_000_0000_01D4C8E0.5A6B2F90
Content-Type: text/html; charset=""utf-8""
Content-Transfer-Encoding: quoted-printable

<html><body><h1>Hello, MHTML!</h1></body></html>

------=_NextPart_000_0000_01D4C8E0.5A6B2F90--";
            if (!File.Exists(mhtmlPath))
            {
                File.WriteAllText(mhtmlPath, mhtmlContent);
            }

            // Open the MHTML file as a stream
            using (FileStream stream = new FileStream(mhtmlPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                // Set image save options for GIF format
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);

                // Define output path
                string outputPath = "output.gif";

                // Convert MHTML to GIF
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}