// Load an SVG file and convert it to PDF using PdfSaveOptions via Converter.ConvertEPUB.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string sourcePath = "sample.svg";
            string outputPath = "output.pdf";

            if (!File.Exists(sourcePath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"lightblue\"/><circle cx=\"100\" cy=\"100\" r=\"80\" fill=\"orange\"/></svg>";
                File.WriteAllText(sourcePath, svgContent);
            }

            PdfSaveOptions options = new PdfSaveOptions();

            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine("SVG converted to PDF successfully. Output: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}