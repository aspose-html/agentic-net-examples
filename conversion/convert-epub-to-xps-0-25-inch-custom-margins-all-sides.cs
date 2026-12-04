// Convert EPUB to XPS with custom margins of 0.25 inch all sides, saving to TinyMargins.xps.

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
            string inputPath = "sample.epub";
            string outputPath = "TinyMargins.xps";

            using (Stream stream = File.OpenRead(inputPath))
            {
                XpsSaveOptions options = new XpsSaveOptions();

                // Define page size (e.g., Letter size 8.5" x 11")
                Size pageSize = new Size(
                    Length.FromInches(8.5),
                    Length.FromInches(11));

                Page page = new Page(pageSize);
                // Set uniform margins of 0.25 inch on all sides
                page.Margin = new Margin(Length.FromInches(0.25));

                options.PageSetup.AnyPage = page;
                // Optional: set background color
                options.BackgroundColor = System.Drawing.Color.White;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to XPS with custom margins.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}