// Load an HTML template file from disk and populate it using an XML data source.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "template.html";
            string xmlDataPath = "data.xml";
            string outputPath = "output.html";

            // Create minimal sample files if they do not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<html><body><h1>{{title}}</h1><p>{{content}}</p></body></html>");
            }

            if (!System.IO.File.Exists(xmlDataPath))
            {
                System.IO.File.WriteAllText(xmlDataPath,
                    "<data><title>Sample Title</title><content>This is sample content.</content></data>");
            }

            // Load the HTML template
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Load XML data source
            string xmlContent = System.IO.File.ReadAllText(xmlDataPath);
            var templateData = new Aspose.Html.Converters.TemplateData(xmlContent);

            // Template load options (default)
            var options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Populate the template
            var resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, options);

            // Save the populated HTML
            resultDocument.Save(outputPath);

            // Clean up
            resultDocument.Dispose();
            document.Dispose();
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}