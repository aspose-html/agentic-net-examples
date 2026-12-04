// Load report.html using HTMLDocument, convert to PDF preserving layout with default PdfSaveOptions, and save report_layout.pdf.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "report.html";
            string outputPath = "report_layout.pdf";

            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath,
                    "<!DOCTYPE html><html><head><title>Sample Report</title></head><body><h1>Report</h1><p>This is a sample report.</p></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}