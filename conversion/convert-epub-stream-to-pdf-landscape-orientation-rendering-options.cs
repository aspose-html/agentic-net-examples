// Convert an EPUB stream to PDF with landscape orientation via rendering options.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "output.pdf";

            System.IO.Stream stream = System.IO.File.OpenRead(inputPath);

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Set landscape orientation by defining a page size where width > height
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(842, 595) // example size in pixels
            );

            Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);

            Console.WriteLine("EPUB has been successfully converted to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Conversion failed: " + ex.Message);
        }
    }
}