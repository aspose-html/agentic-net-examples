// Load an HTML template into an HTMLDocument, create XML TemplateData, and convert using HTMLDocument overload.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // HTML template content
            string htmlContent = "<html><body><p>Hello {{name}}</p></body></html>";
            // XML template data
            string xmlData = "<root><name>World</name></root>";
            // Output file path
            string outputPath = "output.html";

            // Load HTML template into a document (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "");

            // Create TemplateData from XML string
            Aspose.Html.Converters.TemplateData data = new Aspose.Html.Converters.TemplateData(xmlData);

            // Load options for template processing
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert template (returns a new HTMLDocument)
            Aspose.Html.HTMLDocument resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(document, data, options);

            // Save the resulting document
            resultDocument.Save(outputPath);

            // Clean up
            document.Dispose();
            resultDocument.Dispose();

            System.Console.WriteLine("Template conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error during template conversion: " + ex.Message);
        }
    }
}