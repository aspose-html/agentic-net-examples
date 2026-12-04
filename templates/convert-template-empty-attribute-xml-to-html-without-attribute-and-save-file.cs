// Convert template with empty attribute value in XML to produce HTML without that attribute and save file.

using System;
using System.IO;
using System.Linq;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Loading;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML template with a placeholder attribute
            string htmlTemplate = "<html><body><input type=\"checkbox\" checked=\"${checked}\"/></body></html>";

            // Sample XML data where the placeholder value is empty
            string xmlData = "<root><checked></checked></root>";

            // Prepare template content options for XML data
            TemplateContentOptions contentOptions = new TemplateContentOptions(xmlData, TemplateContent.XML);
            TemplateData templateData = new TemplateData(contentOptions);

            // Load options (default)
            TemplateLoadOptions loadOptions = new TemplateLoadOptions();

            // Convert the template using the XML data
            HTMLDocument htmlDocument = Aspose.Html.Converters.Converter.ConvertTemplate(htmlTemplate, string.Empty, templateData, loadOptions);

            // Access the input element to demonstrate that the attribute was omitted
            HTMLInputElement input = (HTMLInputElement)Enumerable.First(htmlDocument.GetElementsByTagName("input"));
            Console.WriteLine("Checked attribute present: " + input.Checked);

            // Save the resulting HTML to a file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            htmlDocument.Save(outputPath);
            Console.WriteLine("HTML saved to: " + outputPath);

            // Clean up
            htmlDocument.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}