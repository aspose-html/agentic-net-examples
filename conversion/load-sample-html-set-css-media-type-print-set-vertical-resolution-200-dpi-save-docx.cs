// Load sample.html, set Css.MediaType to Print and set VerticalResolution 200 DPI, then save DOCX as doc_css_vert_200.docx.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "doc_css_vert_200.docx";

            // Ensure the sample HTML file exists
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Configure DOCX save options
            DocSaveOptions options = new DocSaveOptions();
            // Set CSS media type to Print
            options.Css.MediaType = MediaType.Print;
            // Set vertical resolution to 200 DPI
            options.VerticalResolution = 200;

            // Convert HTML to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}