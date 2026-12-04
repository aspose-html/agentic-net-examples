// Convert EPUB to PDF while customizing page size and margins through PdfSaveOptions.PageSetup.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "output.pdf";

            // Create a placeholder EPUB file if it does not exist
            if (!File.Exists(inputPath))
            {
                using (var fs = File.Create(inputPath)) { }
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.PdfSaveOptions();

                var page = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromPixels(800),
                        Aspose.Html.Drawing.Length.FromPixels(1000)),
                    new Aspose.Html.Drawing.Margin(
                        Aspose.Html.Drawing.Length.FromPixels(50),
                        Aspose.Html.Drawing.Length.FromPixels(50),
                        Aspose.Html.Drawing.Length.FromPixels(50),
                        Aspose.Html.Drawing.Length.FromPixels(50))
                );

                options.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}