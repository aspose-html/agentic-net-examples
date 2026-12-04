// Load a template with {{ImageUrl}} placeholders, populate using XML data, and save HTML with resolved URLs.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML template with placeholder
            string htmlTemplate = "<html><body><img src='{{ImageUrl}}' alt='Sample Image' /></body></html>";

            // Sample XML data providing the value for the placeholder
            string xmlData = "<Data><ImageUrl>https://example.com/sample-image.png</ImageUrl></Data>";

            // Prepare template data from XML
            Aspose.Html.Converters.TemplateContentOptions contentOptions = new Aspose.Html.Converters.TemplateContentOptions(xmlData, Aspose.Html.Converters.TemplateContent.XML);
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(contentOptions);
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert template, resolving placeholders with XML data
            Aspose.Html.HTMLDocument htmlDocument = Aspose.Html.Converters.Converter.ConvertTemplate(htmlTemplate, string.Empty, templateData, loadOptions);

            // Save the resulting HTML
            string outputPath = "output.html";
            htmlDocument.Save(outputPath);

            Console.WriteLine("HTML document saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}