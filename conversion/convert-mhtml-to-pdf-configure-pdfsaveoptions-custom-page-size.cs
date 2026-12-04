// Convert MHTML to PDF and configure PdfSaveOptions to use a custom page size.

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
            // Define input MHTML file and output PDF file paths
            string sourcePath = "sample.mhtml";
            string outputPath = "output.pdf";

            // Ensure the input file exists (create a minimal placeholder if needed)
            if (!File.Exists(sourcePath))
            {
                // Create a simple MHTML file with minimal content
                string minimalMhtml = "From: <saved by Aspose.HTML>\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n------=_NextPart_000_0000\r\nContent-Type: text/html; charset=\"utf-8\"\r\n\r\n<html><body><h1>Sample MHTML</h1></body></html>\r\n------=_NextPart_000_0000--";
                File.WriteAllText(sourcePath, minimalMhtml);
            }

            // Open the MHTML file for reading
            using (FileStream stream = File.OpenRead(sourcePath))
            {
                // Configure PDF save options with a custom page size (e.g., 600x800 points)
                PdfSaveOptions options = new PdfSaveOptions();

                Size customSize = new Size(600, 800);
                Page customPage = new Page(customSize);
                options.PageSetup.AnyPage = customPage;

                // Convert MHTML to PDF
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}