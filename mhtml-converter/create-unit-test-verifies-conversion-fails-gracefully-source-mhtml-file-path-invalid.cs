// Create a unit test that verifies conversion fails gracefully when the source MHTML file path is invalid.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "nonexistent.mhtml";
            string outputPath = "output.pdf";

            // Attempt to load the source MHTML document (expected to fail)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Define PDF save options
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

            // Attempt conversion (should not be reached)
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);

            Console.WriteLine("Conversion unexpectedly succeeded.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Conversion failed as expected: {ex.Message}");
        }
    }
}