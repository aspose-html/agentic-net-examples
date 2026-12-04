// For supplied local HTML, map TargetTypes to lists of ErrorMessage strings and save the map as JSON.

using System;
using System.IO;
using System.Text;
using System.Text.Json.Nodes;

class Program
{
    static void Main()
    {
        try
        {
            // 1. Convert a template using JSON data from a file
            string jsonPath = "data.json";
            if (!File.Exists(jsonPath))
            {
                File.WriteAllText(jsonPath, "{\"title\":\"Hello\"}");
            }
            var templateData = new Aspose.Html.Converters.TemplateData(jsonPath);

            string templatePath = "template.html";
            if (!File.Exists(templatePath))
            {
                File.WriteAllText(templatePath, "<html><body><h1>{{title}}</h1></body></html>");
            }

            var loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();
            var docFromTemplate = Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions);
            string outputPath1 = "output1.html";
            docFromTemplate.Save(outputPath1);
            Console.WriteLine($"Template converted and saved to {outputPath1}");

            // 2. Load HTML content from a file with specific encoding
            string sourcePath = "sample.html";
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<html><body><p>Sample</p></body></html>", Encoding.UTF8);
            }
            string htmlContent = File.ReadAllText(sourcePath, Encoding.GetEncoding("utf-8"));
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            string outputPath2 = "output2.html";
            document.Save(outputPath2);
            Console.WriteLine($"HTML content saved to {outputPath2}");

            // 3. Convert a template using JSON data from a string literal
            var data = new Aspose.Html.Converters.TemplateData("{\"name\":\"World\"}");
            var options = new Aspose.Html.Loading.TemplateLoadOptions();
            var docFromStringData = Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, data, options);
            string outputPath3 = "output3.html";
            docFromStringData.Save(outputPath3);
            Console.WriteLine($"Template with string data saved to {outputPath3}");

            // 4. Use a custom network message handler
            var configuration = new Aspose.Html.Configuration();
            var network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new CustomHandler());

            // Load a document using the custom configuration (triggers the handler)
            var docWithHandler = new Aspose.Html.HTMLDocument("about:blank", "about:blank", configuration);
            string outputPath4 = "output4.html";
            docWithHandler.Save(outputPath4);
            Console.WriteLine($"Document loaded with custom network handler and saved to {outputPath4}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Custom network message handler
class CustomHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Next(context);
        if (context.Response.Content == null) return;

        string json = context.Response.Content.ReadAsString();
        try
        {
            JsonNode node = JsonNode.Parse(json);
            node["newKey"] = "newValue";
            string newJson = node.ToJsonString();
            Console.WriteLine(newJson);
        }
        catch
        {
            // Ignore parsing errors
        }
    }
}