// Load sample.html, set both HorizontalResolution and VerticalResolution to 200 DPI, then save DOCX as doc_dpi_200.docx.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(
                    inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>"
                );
            }

            string htmlContent = System.IO.File.ReadAllText(inputPath);
            string baseUri = new System.Uri(System.IO.Path.GetFullPath(inputPath)).AbsoluteUri;

            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
            options.HorizontalResolution = 200;
            options.VerticalResolution = 200;

            string outputPath = "doc_dpi_200.docx";

            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, outputPath);

            Console.WriteLine("Conversion completed: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}