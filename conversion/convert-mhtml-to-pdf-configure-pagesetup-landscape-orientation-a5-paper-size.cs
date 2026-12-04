// Convert MHTML to PDF and configure PageSetup for landscape orientation and A5 paper size.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.mhtml";
            string outputPath = "output.pdf";

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!-- Minimal MHTML placeholder -->");
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

                var pageSize = new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromMillimeters(210),
                    Aspose.Html.Drawing.Length.FromMillimeters(148));

                var page = new Aspose.Html.Drawing.Page(pageSize);
                pdfOptions.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, outputPath);
            }

            Console.WriteLine("MHTML successfully converted to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}