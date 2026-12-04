// Use HtmlRenderer.RenderToPdf with PdfSaveOptions to specify image compression level for the output.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            if (!System.IO.File.Exists(inputPath))
            {
                string htmlContent = "<html><body><h1>Hello World</h1><img src='https://via.placeholder.com/150'></body></html>";
                System.IO.File.WriteAllText(inputPath, htmlContent);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.JpegQuality = 50; // Set image compression level (0-100)

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during PDF conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}