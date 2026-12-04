// Render an EPUB to PDF with custom top margin of 25 points to accommodate header space.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input EPUB file (ensure this file exists in the working directory)
            string epubPath = "sample.epub";

            // Output directory and PDF file path
            string outputDir = "output";
            System.IO.Directory.CreateDirectory(outputDir);
            string outputPath = System.IO.Path.Combine(outputDir, "converted.pdf");

            // Open EPUB file stream
            using (System.IO.FileStream epubStream = new System.IO.FileStream(epubPath, System.IO.FileMode.Open, System.IO.FileAccess.Read))
            {
                // Create PDF save options
                Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

                // Define a page with custom top margin of 25 points (≈0.3472 inches)
                // Using Length.FromInches to represent points (1 point = 1/72 inch)
                double topMarginInches = 25.0 / 72.0;
                Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Length.FromInches(0),                     // left
                    Aspose.Html.Drawing.Length.FromInches(topMarginInches),      // top
                    Aspose.Html.Drawing.Length.FromInches(0),                     // right
                    Aspose.Html.Drawing.Length.FromInches(0)                      // bottom
                );

                // Define page size (using default A4 size in pixels as an example)
                // A4: 595 x 842 points ≈ 8.27 x 11.69 inches; convert to pixels (96 DPI)
                int pageWidthPixels = (int)(8.27 * 96);
                int pageHeightPixels = (int)(11.69 * 96);
                Aspose.Html.Drawing.Page anyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(pageWidthPixels, pageHeightPixels),
                    pageMargin
                );

                pdfOptions.PageSetup.AnyPage = anyPage;

                // Convert EPUB to PDF
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, pdfOptions, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to PDF at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}