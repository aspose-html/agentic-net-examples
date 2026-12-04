// Convert MHTML to PDF and set JpegQuality to 80 for embedded images.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input MHTML file path
            string inputPath = "input.mhtml";
            // Output PDF file path
            string outputPath = "output.pdf";

            // Ensure the input file exists (create a minimal placeholder if needed)
            if (!File.Exists(inputPath))
            {
                // Create a simple MHTML placeholder (empty content)
                File.WriteAllText(inputPath, string.Empty);
            }

            // Open the source MHTML file stream
            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                // Configure PDF save options with JPEG quality for embedded images
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                options.JpegQuality = 80;

                // Convert MHTML to PDF
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("MHTML has been successfully converted to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion: " + ex.Message);
        }
    }
}