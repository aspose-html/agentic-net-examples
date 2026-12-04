// Convert MHTML to PDF and adjust PdfSaveOptions.PageSetup to landscape orientation for better layout.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.mhtml";
            string outputPath = "output.pdf";

            using (FileStream stream = File.OpenRead(sourcePath))
            {
                PdfSaveOptions options = new PdfSaveOptions();

                // Define a landscape page size (e.g., A4 landscape)
                Size pageSize = new Size(842, 595);
                Page page = new Page(pageSize);
                options.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("MHTML successfully converted to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}