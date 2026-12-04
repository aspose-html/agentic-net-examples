// Implement error handling around Converter.ConvertSVG to catch and log conversion failures for SVG inputs.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "sample.svg";
            if (!File.Exists(svgPath))
            {
                File.WriteAllText(svgPath,
                    "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\">" +
                    "<rect width=\"100\" height=\"100\" fill=\"red\"/></svg>");
            }

            string outputPath = "output.docx";
            var docOptions = new Aspose.Html.Saving.DocSaveOptions();
            docOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            try
            {
                Aspose.Html.Converters.Converter.ConvertSVG(svgPath, docOptions, outputPath);
                Console.WriteLine($"SVG converted successfully to '{outputPath}'.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error converting SVG: {ex.Message}");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Unexpected error: {e.Message}");
        }
    }
}