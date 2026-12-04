// Convert a template that uses {{#foreach}} to iterate over objects with multiple fields, using XML data.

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
            string sourcePath = "template.html";
            string templateDataPath = "data.xml";
            string resultPath = "result.html";

            // Create minimal template file if it doesn't exist
            if (!File.Exists(sourcePath))
            {
                string templateContent = @"
<!DOCTYPE html>
<html>
<head><title>Sample Template</title></head>
<body>
<h1>Products</h1>
<ul>
{{#foreach products}}
    <li>Name: {{name}}, Price: {{price}}</li>
{{/foreach}}
</ul>
</body>
</html>";
                File.WriteAllText(sourcePath, templateContent);
            }

            // Create minimal XML data file if it doesn't exist
            if (!File.Exists(templateDataPath))
            {
                string xmlContent = @"
<root>
    <products>
        <product>
            <name>Apple</name>
            <price>$1.00</price>
        </product>
        <product>
            <name>Banana</name>
            <price>$0.50</price>
        </product>
        <product>
            <name>Cherry</name>
            <price>$2.00</price>
        </product>
    </products>
</root>";
                File.WriteAllText(templateDataPath, xmlContent);
            }

            // Load template data
            TemplateData templateData = new TemplateData(templateDataPath);

            // Load template options (default)
            TemplateLoadOptions options = new TemplateLoadOptions();

            // Load the template HTML document
            HTMLDocument document = new HTMLDocument(sourcePath, new Configuration());

            // Perform template conversion
            HTMLDocument resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, options);

            // Save the resulting HTML
            resultDocument.Save(resultPath);

            Console.WriteLine($"Template conversion completed. Result saved to '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during template conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}