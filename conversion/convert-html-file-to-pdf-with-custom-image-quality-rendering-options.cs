// Convert an HTML file to PDF with custom image quality using rendering options.

using System;
using System.IO;
using System.Drawing;

namespace HTMLToPdfExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string htmlPath = "sample.html";
                string pdfPath = "output.pdf";

                if (!File.Exists(htmlPath))
                {
                    File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, PDF!</h1><img src='https://via.placeholder.com/150' /></body></html>");
                }

                var document = new Aspose.Html.HTMLDocument(htmlPath);

                var options = new Aspose.Html.Saving.PdfSaveOptions();
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;
                options.BackgroundColor = System.Drawing.Color.AliceBlue;
                options.JpegQuality = 80;

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);
                Console.WriteLine("PDF saved to " + pdfPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}