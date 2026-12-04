// Convert MHTML to GIF image while applying ImageSaveOptions.PageSetup margins of 5 points on each side.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.mhtml";
            string outputPath = "output.gif";

            // Ensure the input file exists; create a minimal placeholder if not.
            if (!File.Exists(inputPath))
            {
                // Create a simple MHTML file with minimal content.
                File.WriteAllText(inputPath, "From: <saved by Aspose.Html>\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\n\n------=_NextPart_000_0000\nContent-Type: text/html; charset=\"utf-8\"\n\n<html><body><h1>Sample MHTML</h1></body></html>\n------=_NextPart_000_0000--");
            }

            using (FileStream stream = File.OpenRead(inputPath))
            {
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
                options.PageSetup.AnyPage = new Page(
                    new Size(800, 600),
                    new Margin(5, 5, 5, 5));

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}