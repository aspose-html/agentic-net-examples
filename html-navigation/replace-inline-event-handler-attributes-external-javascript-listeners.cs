// Replace all inline event handler attributes (e.g., onclick) with external JavaScript listeners.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <button onclick=""alert('Hello from inline!')"">Click Me</button>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find all elements with an inline onclick attribute
            var elements = document.QuerySelectorAll("[onclick]");

            // List to store element IDs and their original onclick code
            List<(string Id, string Code)> listeners = new List<(string, string)>();

            for (int i = 0; i < elements.Length; i++)
            {
                Aspose.Html.Dom.Element el = (Aspose.Html.Dom.Element)elements[i];
                string onclickCode = el.GetAttribute("onclick");
                if (!string.IsNullOrEmpty(onclickCode))
                {
                    // Remove the inline attribute
                    el.RemoveAttribute("onclick");

                    // Ensure the element has an ID
                    string id = el.GetAttribute("id");
                    if (string.IsNullOrEmpty(id))
                    {
                        id = $"elem_{i}";
                        el.SetAttribute("id", id);
                    }

                    // Store the mapping for later script generation
                    listeners.Add((id, onclickCode));
                }
            }

            // Generate external JavaScript that adds event listeners
            if (listeners.Count > 0)
            {
                StringBuilder scriptBuilder = new StringBuilder();
                foreach (var item in listeners)
                {
                    // Escape single quotes in the original code
                    string escapedCode = item.Code.Replace("'", "\\'");
                    scriptBuilder.AppendLine(
                        $"document.getElementById('{item.Id}').addEventListener('click', function(event) {{ {escapedCode} }});");
                }

                // Create a <script> element and set its content
                Aspose.Html.Dom.Element scriptEl = document.CreateElement("script");
                Aspose.Html.HTMLElement scriptHtmlEl = (Aspose.Html.HTMLElement)scriptEl;
                scriptHtmlEl.InnerHTML = scriptBuilder.ToString();

                // Append the script to the document body
                if (document.Body != null)
                {
                    document.Body.AppendChild(scriptHtmlEl);
                }
                else
                {
                    // Fallback: append to the document element
                    document.DocumentElement.AppendChild(scriptHtmlEl);
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Processing completed. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}