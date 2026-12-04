// Retrieve JSON‑LD script blocks from the HTML and deserialize them into .NET objects.

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing a JSON‑LD script block
            string htmlContent = "<html><head><script type=\"application/ld+json\">{ \"@context\": \"https://schema.org\", \"@type\": \"Person\", \"name\": \"John Doe\" }</script></head><body></body></html>";

            // Load HTML from string (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <script> elements
            Aspose.Html.Collections.HTMLCollection scriptElements = document.GetElementsByTagName("script");

            for (int i = 0; i < scriptElements.Length; i++)
            {
                Aspose.Html.Dom.Element scriptElement = (Aspose.Html.Dom.Element)scriptElements[i];
                string typeAttr = scriptElement.GetAttribute("type");
                if (typeAttr != null && typeAttr.Equals("application/ld+json", StringComparison.OrdinalIgnoreCase))
                {
                    string json = scriptElement.TextContent;
                    // Parse JSON for inspection
                    JsonNode node = JsonNode.Parse(json);
                    System.Console.WriteLine("Raw JSON‑LD:");
                    System.Console.WriteLine(node.ToJsonString());

                    // Deserialize into .NET object
                    ExampleData data = JsonSerializer.Deserialize<ExampleData>(json);
                    System.Console.WriteLine("Deserialized object:");
                    System.Console.WriteLine($"Type: {data.Type}, Name: {data.Name}");
                }
            }

            // Optionally save the document (not required for this task)
            // document.Save("output.html");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }

    // Class matching the sample JSON‑LD structure
    private class ExampleData
    {
        [JsonPropertyName("@type")]
        public string Type { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }
}