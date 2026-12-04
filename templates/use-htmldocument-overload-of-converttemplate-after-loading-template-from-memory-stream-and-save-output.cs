// Use HTMLDocument overload of ConvertTemplate after loading a template from a memory stream and save output.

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
            // Prepare template HTML content
            string templateHtml = "<html><head><title>{{title}}</title></head><body><h1>{{title}}</h1></body></html>";
            // Load template from memory stream
            MemoryStream templateStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(templateHtml));
            Aspose.Html.HTMLDocument templateDocument = new Aspose.Html.HTMLDocument(templateStream, "about:blank");

            // Prepare template data (JSON file)
            string dataPath = Path.Combine(Directory.GetCurrentDirectory(), "data.json");
            if (!File.Exists(dataPath))
            {
                File.WriteAllText(dataPath, "{\"title\":\"Hello from Aspose.HTML\"}");
            }
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(dataPath);

            // Load options (default)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert template using HTMLDocument overload
            Aspose.Html.HTMLDocument resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(templateDocument, templateData, loadOptions);

            // Save the resulting document
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            resultDocument.Save(outputPath);
            Console.WriteLine("Template conversion completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}