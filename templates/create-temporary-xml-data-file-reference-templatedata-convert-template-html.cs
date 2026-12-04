// Create a temporary XML data file, reference it with TemplateData, and convert a static template to HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare temporary XML data file
            string xmlPath = Path.Combine(Path.GetTempPath(), "data.xml");
            File.WriteAllText(xmlPath, "<root><title>Hello, Aspose!</title></root>");

            // Prepare static HTML template file
            string templatePath = Path.Combine(Path.GetTempPath(), "template.html");
            File.WriteAllText(templatePath,
                "<!DOCTYPE html>" +
                "<html><head><title>Template</title></head>" +
                "<body><h1>{{title}}</h1></body></html>");

            // Output HTML file path
            string outputPath = Path.Combine(Path.GetTempPath(), "result.html");

            // Load the template as an HTMLDocument
            Aspose.Html.HTMLDocument templateDocument = new Aspose.Html.HTMLDocument(
                templatePath,
                new Aspose.Html.Configuration());

            // Create TemplateData from the XML file
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(xmlPath);

            // Load options for template processing
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template with the data
            Aspose.Html.HTMLDocument resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(
                templateDocument,
                templateData,
                loadOptions);

            // Save the resulting HTML
            resultDocument.Save(outputPath);

            // Clean up
            resultDocument.Dispose();
            templateDocument.Dispose();

            Console.WriteLine("Template conversion completed successfully.");
            Console.WriteLine("Result saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}