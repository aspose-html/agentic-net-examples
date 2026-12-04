// Convert an HTMLDocument to PDF while adjusting PdfSaveOptions.JpegQuality to 60 for higher compression.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string sourcePath = "input.html";
                string savePath = "output.pdf";

                if (!System.IO.File.Exists(sourcePath))
                {
                    System.IO.File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, PDF!</h1></body></html>");
                }

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                options.JpegQuality = 60;
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
                System.Console.WriteLine("PDF saved to " + savePath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}