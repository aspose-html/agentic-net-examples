// Populate a template with hierarchical XML data to produce nested unordered lists in HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample hierarchical XML data
            string xmlData = @"<root>
    <item name='Item 1'>
        <item name='Subitem 1.1' />
        <item name='Subitem 1.2' />
    </item>
    <item name='Item 2' />
</root>";

            // Template HTML with a placeholder for the data
            string templateHtml = @"<html>
<head><title>Sample Template</title></head>
<body>
<h1>Catalog</h1>
{{content}}
</body>
</html>";

            // Load the template as an HTMLDocument (inline content)
            var templateDoc = new Aspose.Html.HTMLDocument(templateHtml, "about:blank");

            // Prepare template data from the XML string
            var templateData = new Aspose.Html.Converters.TemplateData(xmlData);

            // Load options (default)
            var loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template with the hierarchical data
            var resultDoc = Aspose.Html.Converters.Converter.ConvertTemplate(templateDoc, templateData, loadOptions);

            // Save the resulting HTML
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            resultDoc.Save(outputPath);

            Console.WriteLine("Template conversion completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}