// Load HTML template containing multiple inline expressions, bind XML data, and save fully populated HTML file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input template and output paths
            string inputPath = "template.html";
            string outputPath = "output.html";

            // Create a minimal HTML template with inline expressions
            string templateContent = @"
<!DOCTYPE html>
<html>
<head><title>{{title}}</title></head>
<body>
<h1>{{title}}</h1>
<p>{{body}}</p>
</body>
</html>";
            File.WriteAllText(inputPath, templateContent);

            // XML data to bind to the template
            string xmlData = @"
<root>
    <title>Welcome to Aspose.HTML</title>
    <body>This is a populated template using XML data.</body>
</root>";

            // Load the HTML template
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Prepare template data
            Aspose.Html.Converters.TemplateData data = new Aspose.Html.Converters.TemplateData(xmlData);

            // Load options (default settings)
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert template with data
            Aspose.Html.HTMLDocument resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(document, data, options);

            // Save the populated HTML
            resultDocument.Save(outputPath);
            
            Console.WriteLine($"Template processed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}