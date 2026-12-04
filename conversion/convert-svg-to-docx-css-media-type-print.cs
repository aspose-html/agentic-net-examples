// Convert an SVG file to DOCX with Css.MediaType set to Print, save as css_enabled.docx.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html.Rendering;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output DOCX paths
            string inputPath = "sample.svg";
            string outputPath = "css_enabled.docx";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                File.WriteAllText(inputPath, svgContent);
            }

            // Configure DocSaveOptions with CSS media type set to Print
            DocSaveOptions options = new DocSaveOptions();
            options.Css.MediaType = MediaType.Print;

            // Convert SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}