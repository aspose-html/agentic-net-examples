// Convert EPUB to BMP with ImageSaveOptions.Margins set to 10 pixels on all sides.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                // Create a minimal empty EPUB file placeholder
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            System.IO.Stream stream = File.OpenRead(inputPath);

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(0, 0),
                new Aspose.Html.Drawing.Margin(10));

            Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}