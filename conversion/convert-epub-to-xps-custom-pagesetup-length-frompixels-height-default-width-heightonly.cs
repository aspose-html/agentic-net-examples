// Convert EPUB to XPS with custom PageSetup using Length.FromPixels for height and default width, saving to HeightOnly.xps.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "HeightOnly.xps";

            using (Stream stream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.XpsSaveOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page();
                options.PageSetup.AnyPage.Size = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromPixels(0),          // default width
                    Aspose.Html.Drawing.Length.FromPixels(1000));      // custom height

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                Console.WriteLine("EPUB successfully converted to XPS.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}