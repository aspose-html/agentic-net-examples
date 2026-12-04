// Load an SVG from a URL and convert it to DOCX with custom DocSaveOptions.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Doc;
using Aspose.Html.Rendering;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // URL of the SVG to convert
            string svgUrl = "https://dev.w3.org/SVG/tools/svgweb/samples/svg-files/helloworld.svg";

            // Output DOCX file path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.docx");

            // Configure DocSaveOptions
            DocSaveOptions options = new DocSaveOptions();
            options.DocumentFormat = DocumentFormat.DOCX;
            options.BackgroundColor = Color.White;
            options.Css.MediaType = MediaType.Screen;

            // Perform conversion from SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(svgUrl, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}