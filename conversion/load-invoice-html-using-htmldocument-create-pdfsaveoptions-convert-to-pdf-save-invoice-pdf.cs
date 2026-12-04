// Load invoice.html using HTMLDocument, create PdfSaveOptions, convert to PDF, and save invoice.pdf.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "invoice.html";
            string outputPath = "invoice.pdf";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<html><body><h1>Invoice</h1><p>Sample invoice content.</p></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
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