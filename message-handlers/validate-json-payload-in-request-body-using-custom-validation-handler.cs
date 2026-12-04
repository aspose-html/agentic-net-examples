// Validate JSON payload in request body using a custom validation handler.

using System;
using System.Text.Json.Nodes;
using Aspose.Html.Net;

class CustomValidationHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        // Continue the pipeline
        Next(context);

        // If there is no response content, exit
        if (context.Response.Content == null)
            return;

        // Read the response body as a string
        string json = context.Response.Content.ReadAsString();

        try
        {
            // Parse the JSON payload
            JsonNode node = JsonNode.Parse(json);

            // Add a custom property for demonstration
            node["validated"] = "true";

            // Output the modified JSON
            string newJson = node.ToJsonString();
            Console.WriteLine("Modified JSON payload:");
            Console.WriteLine(newJson);
        }
        catch
        {
            // Parsing failed – not a JSON payload
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration and obtain the network service
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();

            // Register the custom validation handler
            network.MessageHandlers.Add(new CustomValidationHandler());

            // Load a sample URL that returns JSON (the request will pass through the handler)
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("https://httpbin.org/json", configuration))
            {
                // Save the document to trigger the request and handler execution
                document.Save("output.html");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}