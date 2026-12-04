// Generate an HTML email body from a template with recipient name and message placeholders, using XML data.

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
            // Define file paths
            string templatePath = "email_template.html";
            string dataPath = "email_data.xml";
            string outputPath = "email_body.html";

            // Create a simple HTML template with placeholders
            string templateContent = "<html><body><h1>Hello, ${Name}!</h1><p>${Message}</p></body></html>";
            File.WriteAllText(templatePath, templateContent);

            // Create XML data matching the placeholders
            string xmlData = "<Data><Name>John Doe</Name><Message>Welcome to our service.</Message></Data>";
            File.WriteAllText(dataPath, xmlData);

            // Load the template as an HTMLDocument (inline content)
            string templateHtml = File.ReadAllText(templatePath);
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(templateHtml, "about:blank");

            // Load the XML data as TemplateData
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(dataPath);

            // Template load options (default)
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Perform template conversion
            Aspose.Html.HTMLDocument resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, options);

            // Save the resulting HTML email body
            resultDocument.Save(outputPath);

            Console.WriteLine("Email body generated successfully at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}