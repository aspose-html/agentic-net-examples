// Convert EPUB to DOCX with custom margins of 0.5 inch left/right and 1 inch top/bottom, saving to CustomMargins.docx.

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
            string sourcePath = "sample.epub";
            string outputPath = "CustomMargins.docx";

            // Configure DOCX save options with custom margins
            DocSaveOptions options = new DocSaveOptions();

            // Margins: left/right = 0.5 inch, top/bottom = 1 inch
            Margin margin = new Margin(
                Length.FromInches(0.5), // left
                Length.FromInches(1),   // top
                Length.FromInches(0.5), // right
                Length.FromInches(1)    // bottom
            );

            // Page size (US Letter: 8.5 x 11 inches)
            Size pageSize = new Size(
                Length.FromInches(8.5),
                Length.FromInches(11)
            );

            Page page = new Page(pageSize, margin);
            options.PageSetup.AnyPage = page;

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertEPUB(sourcePath, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}