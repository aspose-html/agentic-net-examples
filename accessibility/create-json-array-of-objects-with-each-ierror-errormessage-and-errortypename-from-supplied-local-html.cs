// For supplied local HTML, create a JSON array of objects containing each IError's ErrorMessage and ErrorTypeName.

using System;
using System.IO;
using System.Text.Json.Nodes;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";

            // Accessibility validation
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var validationResult = validator.Validate(document);

            if (!validationResult.Success)
            {
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult detail in validationResult.Details)
                {
                    if (!detail.Success)
                    {
                        Console.WriteLine(detail.Rule.Code + " - " + detail.Rule.Description);
                        foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in detail.Errors)
                        {
                            Aspose.Html.Accessibility.IError error = techResult.Error;
                            Console.WriteLine(error.ErrorMessage);
                            if (error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                            {
                                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)error.Target.Item;
                                Console.WriteLine(element.OuterHTML);
                            }
                        }
                    }
                }
            }

            // Custom network message handler
            var configuration = new Aspose.Html.Configuration();
            var network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new CustomHandler());

            // Load document with configuration and save
            using (var docWithConfig = new Aspose.Html.HTMLDocument(htmlContent, "about:blank", configuration))
            {
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
                docWithConfig.Save(outputPath);
                Console.WriteLine($"Document saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

// Custom network message handler
class CustomHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        // Continue the pipeline
        Next(context);

        if (context.Response?.Content == null)
            return;

        string json = context.Response.Content.ReadAsString();
        try
        {
            JsonNode node = JsonNode.Parse(json);
            // Example modification: set a property named "example" to "modified"
            node["example"] = "modified";
            string newJson = node.ToJsonString();
            Console.WriteLine("Modified JSON:");
            Console.WriteLine(newJson);
        }
        catch
        {
            // Ignore parsing errors
        }
    }
}