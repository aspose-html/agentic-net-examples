// Enable IsTaggedPdf, set HorizontalResolution 120 DPI, render taggedResolution.html to TaggedResolution.pdf.

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "taggedResolution.html";
            string outputPath = "TaggedResolution.pdf";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.IsTaggedPdf = true;
            options.HorizontalResolution = 120;
            options.VerticalResolution = 120;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            System.Console.WriteLine("PDF generated successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}