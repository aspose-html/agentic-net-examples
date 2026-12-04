// Set ImageSaveOptions.PageSetup top margin to 20mm before converting EPUB to PNG, producing image with increased top whitespace.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "output.png";

            // Create a minimal EPUB file if it does not exist (for demonstration purposes)
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllBytes(inputPath, new byte[0]);
            }

            System.IO.Stream stream = System.IO.File.OpenRead(inputPath);

            var options = new Aspose.Html.Saving.ImageSaveOptions();

            var page = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(800, 600),
                new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Unit.FromMillimeters(0),
                    Aspose.Html.Drawing.Unit.FromMillimeters(20),
                    Aspose.Html.Drawing.Unit.FromMillimeters(0),
                    Aspose.Html.Drawing.Unit.FromMillimeters(0)));

            options.PageSetup.AnyPage = page;

            Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);

            Console.WriteLine("EPUB converted to PNG with top margin set to 20mm: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}