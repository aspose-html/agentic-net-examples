// Generate a temporary HTML template with a {{#foreach}} navigation links loop, populate using XML, and save output.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeHtmlTemplateExample");
            Directory.CreateDirectory(tempFolder);

            string templatePath = Path.Combine(tempFolder, "template.html");
            string dataPath = Path.Combine(tempFolder, "data.xml");
            string outputPath = Path.Combine(tempFolder, "output.html");

            // Create a simple HTML template with a foreach loop
            string templateContent = @"<!DOCTYPE html>
<html>
<head><title>Sample Template</title></head>
<body>
<nav>
<ul>
{{#foreach items}}
<li><a href=""{{url}}"">{{title}}</a></li>
{{/foreach}}
</ul>
</nav>
</body>
</html>";
            File.WriteAllText(templatePath, templateContent);

            // Create XML data source
            string xmlContent = @"<root>
  <items>
    <item>
      <url>page1.html</url>
      <title>Page 1</title>
    </item>
    <item>
      <url>page2.html</url>
      <title>Page 2</title>
    </item>
    <item>
      <url>page3.html</url>
      <title>Page 3</title>
    </item>
  </items>
</root>";
            File.WriteAllText(dataPath, xmlContent);

            // Load template data from XML
            var templateData = new Aspose.Html.Converters.TemplateData(dataPath);

            // Load template HTML document
            var loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();
            var templateDocument = new Aspose.Html.HTMLDocument(templatePath, new Aspose.Html.Configuration());

            // Perform template conversion
            var resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(templateDocument, templateData, loadOptions);

            // Save the populated HTML output
            resultDocument.Save(outputPath);

            Console.WriteLine($"Template processed successfully. Output saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}