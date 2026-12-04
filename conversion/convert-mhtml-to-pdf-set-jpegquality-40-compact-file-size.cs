// Convert MHTML to PDF and set JpegQuality to 40 to produce a compact file size.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.pdf";

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><p>Sample MHTML content</p></body></html>");
            }

            using (FileStream stream = File.OpenRead(inputPath))
            {
                var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                pdfOptions.JpegQuality = 40;
                pdfOptions.BackgroundColor = System.Drawing.Color.Beige;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, outputPath);
            }

            Console.WriteLine("MHTML successfully converted to PDF with JPEG quality 40.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}