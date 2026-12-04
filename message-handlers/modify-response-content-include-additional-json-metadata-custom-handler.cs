// Modify response content to include additional JSON metadata via a custom handler.

using System;
using System.IO;
using System.Text.Json.Nodes;
using Aspose.Html.Net;
using Aspose.Html.Services;

class JsonMetadataHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Next(context);
        if (context.Response.Content == null)
            return;

        string json = context.Response.Content.ReadAsString();
        try
        {
            JsonNode node = JsonNode.Parse(json);
            node["added"] = "true";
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

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration
            var configuration = new Aspose.Html.Configuration();

            // Get network service and add custom handler
            INetworkService network = configuration.GetService<INetworkService>();
            network.MessageHandlers.Add(new JsonMetadataHandler());

            // Load a JSON resource (the response will be intercepted by the handler)
            string sourceUrl = "https://jsonplaceholder.typicode.com/todos/1";
            var document = new Aspose.Html.HTMLDocument(sourceUrl, configuration);

            // Save the (HTML) document to a file
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}