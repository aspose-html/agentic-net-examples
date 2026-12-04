// Convert an HTML string directly to PDF by calling Converter.ConvertHTML with baseUri, PdfSaveOptions, and a file path.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string html = "<html><body><h1>Hello, PDF!</h1></body></html>";
                string baseUri = "about:blank";
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                string outputPath = "output.pdf";

                Aspose.Html.Converters.Converter.ConvertHTML(html, baseUri, options, outputPath);

                System.Console.WriteLine("PDF conversion succeeded. Saved to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error during conversion: " + ex.Message);
            }
        }
    }
}