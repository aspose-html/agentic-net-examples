// Populate a template with a {{#foreach}} loop for product features using XML data and generate HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample XML data file
            string xmlPath = "features.xml";
            string xmlContent = @"<root>
    <features>
        <feature>Fast performance</feature>
        <feature>Easy integration</feature>
        <feature>Cross‑platform support</feature>
    </features>
</root>";
            File.WriteAllText(xmlPath, xmlContent);

            // Template with a foreach loop for product features
            string htmlTemplate = @"<html>
<head><title>Product Features</title></head>
<body>
<h1>Product Features</h1>
<ul>
{{#foreach feature}}
    <li>{{feature}}</li>
{{/foreach}}
</ul>
</body>
</html>";

            // Set up template data source (XML)
            Aspose.Html.Converters.TemplateContentOptions templateOptions =
                new Aspose.Html.Converters.TemplateContentOptions(xmlPath, Aspose.Html.Converters.TemplateContent.XML);
            Aspose.Html.Converters.TemplateData templateData =
                new Aspose.Html.Converters.TemplateData(templateOptions);

            // Load options (default)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions =
                new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert template to HTML document
            Aspose.Html.HTMLDocument htmlDocument =
                Aspose.Html.Converters.Converter.ConvertTemplate(htmlTemplate, string.Empty, templateData, loadOptions);

            // Save the generated HTML
            string outputPath = "output.html";
            htmlDocument.Save(outputPath);

            // Clean up
            htmlDocument.Dispose();

            Console.WriteLine($"HTML generated successfully at: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}