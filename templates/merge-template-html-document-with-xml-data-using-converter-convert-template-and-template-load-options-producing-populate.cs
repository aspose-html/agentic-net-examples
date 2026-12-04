// Merge a template HTMLDocument with XML data using Converter.ConvertTemplate and TemplateLoadOptions, producing a populated HTMLDocument.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "template.html";
            string templateDataPath = "data.xml";
            string resultPath = "output.html";

            // Create minimal sample files if they do not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath,
                    "<html><body><h1>{{title}}</h1><p>{{content}}</p></body></html>");
            }

            if (!System.IO.File.Exists(templateDataPath))
            {
                System.IO.File.WriteAllText(templateDataPath,
                    "<root><title>Hello World</title><content>This is sample content.</content></root>");
            }

            // Load the template HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath, new Aspose.Html.Configuration());

            // Load the XML data for the template
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(templateDataPath);

            // Set template load options (default settings)
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Merge template with data
            Aspose.Html.HTMLDocument resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, options);

            // Save the populated document
            resultDocument.Save(resultPath);

            // Clean up
            document.Dispose();
            resultDocument.Dispose();

            Console.WriteLine("Template merged successfully. Output saved to: " + resultPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}