// Insert a single value using {{OrderId}} placeholder in a template populated from XML data.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML template with placeholder
            string htmlTemplate = "<html><body><p>Order ID: {{OrderId}}</p></body></html>";

            // Sample XML data providing the value for the placeholder
            string xmlData = "<Data><OrderId>12345</OrderId></Data>";

            // Prepare template content options for XML data
            Aspose.Html.Converters.TemplateContentOptions contentOptions = new Aspose.Html.Converters.TemplateContentOptions(
                xmlData,
                Aspose.Html.Converters.TemplateContent.XML);

            // Create template data from the content options
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(contentOptions);

            // Load options for the template (default settings)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template by injecting the XML data
            Aspose.Html.HTMLDocument htmlDocument = Aspose.Html.Converters.Converter.ConvertTemplate(
                htmlTemplate,
                string.Empty,
                templateData,
                loadOptions);

            // Save the resulting HTML document
            string outputPath = "output.html";
            htmlDocument.Save(outputPath);

            Console.WriteLine("Template processed and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}