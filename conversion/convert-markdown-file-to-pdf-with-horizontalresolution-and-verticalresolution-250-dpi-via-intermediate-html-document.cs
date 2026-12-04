// Convert a Markdown file to a PDF while specifying both HorizontalResolution and VerticalResolution of 250 DPI through an intermediate HTMLDocument.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string sourcePath = "input.md";
                string savePath = "output.pdf";

                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                options.HorizontalResolution = 250;
                options.VerticalResolution = 250;

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
                System.Console.WriteLine("Conversion completed successfully.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}