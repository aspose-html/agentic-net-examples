// Use TemplateData from an XML file containing nested elements to populate a complex template.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string templatePath = "template.html";
            string dataPath = "data.xml";
            string outputPath = "result.html";

            // Create a minimal template file if it doesn't exist
            if (!File.Exists(templatePath))
            {
                string templateContent = @"
<!DOCTYPE html>
<html>
<head><title>{{Title}}</title></head>
<body>
<h1>{{Header}}</h1>
<ul>
{{#Items}}
<li>{{Name}} - {{Value}}</li>
{{/Items}}
</ul>
</body>
</html>";
                File.WriteAllText(templatePath, templateContent);
            }

            // Create a minimal XML data file if it doesn't exist
            if (!File.Exists(dataPath))
            {
                string dataContent = @"
<Root>
    <Title>Sample Report</Title>
    <Header>Data Overview</Header>
    <Items>
        <Item>
            <Name>Item A</Name>
            <Value>100</Value>
        </Item>
        <Item>
            <Name>Item B</Name>
            <Value>200</Value>
        </Item>
    </Items>
</Root>";
                File.WriteAllText(dataPath, dataContent);
            }

            // Load the template HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(templatePath);

            // Load template data from the XML file
            Aspose.Html.Converters.TemplateData data = new Aspose.Html.Converters.TemplateData(dataPath);

            // Set template load options (optional)
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template with the data
            Aspose.Html.HTMLDocument resultDoc = Aspose.Html.Converters.Converter.ConvertTemplate(document, data, options);

            // Save the resulting HTML
            resultDoc.Save(outputPath);

            Console.WriteLine($"Template conversion completed. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}