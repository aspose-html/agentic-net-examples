// Load HTML string, apply PdfRenderingOptions.JpegQuality 85, render PDF with screen CSS, and save.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string htmlContent = "<!DOCTYPE html><html><head><style>body {font-family:Arial;}</style></head><body><h1>Hello, PDF!</h1><p>This is a sample HTML rendered to PDF.</p></body></html>";
                string pdfPath = "output.pdf";

                Aspose.Html.Url baseUri = new Aspose.Html.Url("about:blank");
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                options.JpegQuality = 85;
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Screen;

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}