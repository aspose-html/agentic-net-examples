// Specify XML data source using TemplateContentOptions with TemplateContent.XML and convert template to HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define the HTML template (as a string)
            string templateHtml = "<html><body><h1>{{title}}</h1></body></html>";

            // Define the XML data source (as a string)
            string xmlData = "<data><title>Hello World from XML</title></data>";

            // Create TemplateContentOptions specifying XML content
            Aspose.Html.Converters.TemplateContentOptions contentOptions = new Aspose.Html.Converters.TemplateContentOptions(xmlData, Aspose.Html.Converters.TemplateContent.XML);

            // Create TemplateData using the content options
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(contentOptions);

            // Load options for the template (default settings)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template with the XML data to an HTMLDocument
            Aspose.Html.HTMLDocument htmlDocument = Aspose.Html.Converters.Converter.ConvertTemplate(templateHtml, string.Empty, templateData, loadOptions);

            // Save the resulting HTML to a file
            string outputPath = "output.html";
            htmlDocument.Save(outputPath);

            // Clean up
            htmlDocument.Dispose();

            Console.WriteLine("Template conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}