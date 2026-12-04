// Convert an HTML file to PDF with image quality set to 80 percent.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlPath = "input.html";
            string outputPath = "output.pdf";

            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath, "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(htmlPath);

            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.JpegQuality = 80;
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.BackgroundColor = System.Drawing.Color.White;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}