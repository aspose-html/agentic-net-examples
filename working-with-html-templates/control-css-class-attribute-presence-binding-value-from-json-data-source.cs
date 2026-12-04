// Control the presence of a CSS class attribute by binding its value from the JSON data source.

using System;
using System.Text.Json;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Binding Example</title></head>
<body>
    <div id=""item1"">First item</div>
    <p id=""item2"">Second item</p>
</body>
</html>";

            // Sample JSON data mapping element IDs to CSS class names
            string jsonContent = @"{
    ""item1"": ""highlight"",
    ""item2"": ""lowlight""
}";

            // Load HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Parse JSON
            using (JsonDocument jsonDoc = JsonDocument.Parse(jsonContent))
            {
                foreach (JsonProperty property in jsonDoc.RootElement.EnumerateObject())
                {
                    string elementId = property.Name;
                    string classValue = property.Value.GetString();

                    // Find element by ID
                    Aspose.Html.Dom.Element element = document.GetElementById(elementId);
                    if (element is Aspose.Html.HTMLElement htmlElement)
                    {
                        // Set or update the class attribute
                        htmlElement.SetAttribute("class", classValue);
                    }
                }
            }

            // Save the modified document
            document.Save("output.html");
            Console.WriteLine("Document saved as output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}