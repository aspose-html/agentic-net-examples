// Load HTML template, bind XML where attr element holds attribute name, convert, and save HTML with dynamic attribute.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Loading;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "template.html";
            string xmlPath = "data.xml";
            string outputPath = "output.html";

            // Create minimal sample files if they do not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<html><body><div attr=\"{{attr}}\">Hello</div></body></html>");
            }

            if (!File.Exists(xmlPath))
            {
                File.WriteAllText(xmlPath,
                    "<root><attr>dynamic-value</attr></root>");
            }

            // Load the HTML template
            HTMLDocument document = new HTMLDocument(inputPath);

            // Load XML data
            string xmlContent = File.ReadAllText(xmlPath);
            TemplateData data = new TemplateData(xmlContent);

            // Template load options (default)
            TemplateLoadOptions options = new TemplateLoadOptions();

            // Convert template with bound data
            HTMLDocument resultDoc = Aspose.Html.Converters.Converter.ConvertTemplate(document, data, options);

            // Save the resulting HTML
            resultDoc.Save(outputPath);
            Console.WriteLine("Converted HTML saved to: " + outputPath);

            // Cleanup
            resultDoc.Dispose();
            document.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}