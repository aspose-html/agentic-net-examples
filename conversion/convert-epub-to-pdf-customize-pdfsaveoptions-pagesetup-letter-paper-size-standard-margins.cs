// Convert EPUB to PDF and customize PdfSaveOptions.PageSetup to use Letter paper size with standard margins.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file and output PDF file paths
            string inputPath = "sample.epub";
            string outputPath = "output.pdf";

            // Ensure the input file exists (create a minimal placeholder if not)
            if (!File.Exists(inputPath))
            {
                // Create a minimal empty EPUB file (just for demonstration)
                using (FileStream placeholder = File.Create(inputPath))
                {
                    // Write minimal EPUB header bytes (ZIP file signature) to avoid format errors
                    byte[] zipSignature = new byte[] { 0x50, 0x4B, 0x03, 0x04 };
                    placeholder.Write(zipSignature, 0, zipSignature.Length);
                }
            }

            // Open the EPUB file as a read-only stream
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                // Configure PDF save options with Letter size (8.5" x 11") and standard margins (0.5")
                PdfSaveOptions options = new PdfSaveOptions();

                // Create a page with Letter dimensions
                Page page = new Page(
                    new Size(
                        Length.FromInches(8.5),
                        Length.FromInches(11)
                    )
                );

                // Set uniform margins of 0.5 inches on all sides
                page.Margin = new Margin(Length.FromInches(0.5));

                // Assign the page setup to the options
                options.PageSetup.AnyPage = page;

                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            Console.WriteLine("EPUB successfully converted to PDF at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}