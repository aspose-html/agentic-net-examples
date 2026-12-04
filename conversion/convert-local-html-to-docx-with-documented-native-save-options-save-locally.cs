// Convert supplied local HTML to DOCX with the documented native save options and save the result locally.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Doc;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.html";
            string outputPath = "output.docx";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(sourcePath, htmlContent);
            }

            // Configure DOCX save options
            DocSaveOptions saveOptions = new DocSaveOptions();
            // Set the document format explicitly (DOCX is the default)
            saveOptions.DocumentFormat = DocumentFormat.DOCX;

            // Convert HTML to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, "", saveOptions, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}