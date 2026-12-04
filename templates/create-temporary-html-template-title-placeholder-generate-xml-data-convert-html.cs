// Create a temporary HTML template with a {{Title}} placeholder, generate XML data, and convert to HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Loading;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define temporary HTML template with placeholder
            string htmlTemplate = "<html><head><title>{{Title}}</title></head><body><h1>{{Title}}</h1></body></html>";

            // Define XML data source
            string xmlData = "<root><Title>Hello World</Title></root>";

            // Prepare template data
            TemplateContentOptions contentOptions = new TemplateContentOptions(xmlData, TemplateContent.XML);
            TemplateData templateData = new TemplateData(contentOptions);
            TemplateLoadOptions loadOptions = new TemplateLoadOptions();

            // Convert template to HTMLDocument
            HTMLDocument htmlDocument = Aspose.Html.Converters.Converter.ConvertTemplate(htmlTemplate, string.Empty, templateData, loadOptions);

            // Save the resulting HTML
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            htmlDocument.Save(outputPath);

            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}