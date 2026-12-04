// Enable IsTaggedPdf in PdfRenderingOptions, render policy.html to TaggedRender.pdf to generate PDF tags.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "policy.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Policy</title></head><body><h1>Policy Document</h1></body></html>");
            }

            string outputPath = "TaggedRender.pdf";

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.IsTaggedPdf = true;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF generated with tags at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}