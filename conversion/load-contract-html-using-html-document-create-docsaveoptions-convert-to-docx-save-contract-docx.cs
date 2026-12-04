// Load contract.html using HTMLDocument, create DocSaveOptions, convert to DOCX, and save contract.docx.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "contract.html";
            string outputPath = "contract.docx";

            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Contract</title></head><body><h1>Sample Contract</h1><p>This is a sample contract.</p></body></html>";
                File.WriteAllText(sourcePath, sampleHtml);
            }

            HTMLDocument document = new HTMLDocument(sourcePath);
            DocSaveOptions options = new DocSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}