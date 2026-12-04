// Create a template file on disk with header, footer, and content placeholders, and populate using XML data.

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
            string xmlDataPath = "data.xml";
            string outputPath = "output.html";

            // Create a simple HTML template with placeholders
            string templateContent = @"
<!DOCTYPE html>
<html>
<head>
    <title>Template Example</title>
</head>
<body>
    <header>{{header}}</header>
    <main>{{content}}</main>
    <footer>{{footer}}</footer>
</body>
</html>";
            File.WriteAllText(templatePath, templateContent);

            // Create XML data file matching the placeholders
            string xmlContent = @"
<root>
    <header>Sample Header</header>
    <content>This is the main content populated from XML.</content>
    <footer>Sample Footer</footer>
</root>";
            File.WriteAllText(xmlDataPath, xmlContent);

            // Load the template as an HTMLDocument
            var config = new Aspose.Html.Configuration();
            Aspose.Html.HTMLDocument templateDoc = new Aspose.Html.HTMLDocument(templatePath, config);

            // Prepare template data and load options
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(xmlDataPath);
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template with the XML data
            Aspose.Html.HTMLDocument resultDoc = Aspose.Html.Converters.Converter.ConvertTemplate(templateDoc, templateData, loadOptions);

            // Save the populated result
            resultDoc.Save(outputPath);

            // Clean up
            resultDoc.Dispose();
            templateDoc.Dispose();

            Console.WriteLine("Template processing completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}