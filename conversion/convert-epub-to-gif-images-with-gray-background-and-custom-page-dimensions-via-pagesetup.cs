// Convert an EPUB to GIF images with gray background and custom page dimensions via PageSetup.

using System;
using System.IO;
using System.Drawing;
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
            // Input EPUB file
            System.IO.Stream stream = System.IO.File.OpenRead("sample.epub");

            // Output GIF file (or pattern)
            System.String outputPath = "output.gif";

            // Configure image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            options.UseAntialiasing = true;
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.BackgroundColor = System.Drawing.Color.Gray;

            // Custom page size and margins
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(800, 600),
                new Aspose.Html.Drawing.Margin(20, 20, 20, 20));
            options.PageSetup.AnyPage = page;

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);

            System.Console.WriteLine("EPUB conversion to GIF completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}