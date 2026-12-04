// Convert a template that uses conditional attribute binding for readonly fields based on data flags.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML template with conditional attribute binding
            string htmlTemplate = @"
<!DOCTYPE html>
<html>
<body>
<input type='text' id='myInput' readonly='{{readonly}}' />
</body>
</html>";

            // Sample XML data providing the flag for the readonly attribute
            string xmlData = @"<data><readonly>true</readonly></data>";

            // Output file path
            string outputPath = "output.html";

            // Load the template as an HTMLDocument (inline content)
            Aspose.Html.HTMLDocument templateDocument = new Aspose.Html.HTMLDocument(htmlTemplate, "about:blank");

            // Prepare template data (XML)
            Aspose.Html.Converters.TemplateContentOptions contentOptions = new Aspose.Html.Converters.TemplateContentOptions(xmlData, Aspose.Html.Converters.TemplateContent.XML);
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(contentOptions);

            // Load options (default)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template with the provided data
            Aspose.Html.HTMLDocument resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(templateDocument, templateData, loadOptions);

            // Save the resulting HTML
            resultDocument.Save(outputPath);

            Console.WriteLine($"Template conversion completed. Result saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}