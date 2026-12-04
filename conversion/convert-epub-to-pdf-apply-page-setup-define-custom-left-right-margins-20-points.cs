// Convert EPUB to PDF and apply PdfSaveOptions.PageSetup to define custom left and right margins of 20 points.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file and output PDF path
            string inputPath = "sample.epub";
            string outputFolder = "output";
            string outputPath = Path.Combine(outputFolder, "converted.pdf");

            // Ensure output directory exists
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Open EPUB file stream
            using (FileStream stream = File.OpenRead(inputPath))
            {
                // Configure PDF save options with custom left and right margins (20 points)
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

                // Page size (A4) in inches
                Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.27),   // width
                    Aspose.Html.Drawing.Length.FromInches(11.69)   // height
                );

                // Margins: left and right = 20 points (20/72 inches), top and bottom = 0
                Aspose.Html.Drawing.Margin margins = new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Length.FromInches(20.0 / 72), // left
                    Aspose.Html.Drawing.Length.FromInches(0),        // top
                    Aspose.Html.Drawing.Length.FromInches(20.0 / 72), // right
                    Aspose.Html.Drawing.Length.FromInches(0)         // bottom
                );

                // Create page with size and margins
                Aspose.Html.Drawing.Page anyPage = new Aspose.Html.Drawing.Page(pageSize, margins);
                options.PageSetup.AnyPage = anyPage;

                // Convert EPUB to PDF
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to PDF at:");
            Console.WriteLine(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}