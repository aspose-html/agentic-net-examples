// Load HTML, collect headings with QuerySelectorAll, generate missing IDs, and save modified HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<h1>Title</h1>
<h2 id=""existing-id"">Subtitle</h2>
<h3>Section</h3>
<p>Some content.</p>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all heading elements
            var headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");

            // Assign missing IDs
            for (int i = 0; i < headings.Length; i++)
            {
                var node = headings[i];
                var element = (Aspose.Html.HTMLElement)node;
                if (!element.HasAttribute("id"))
                {
                    string generatedId = $"heading-{i}";
                    element.SetAttribute("id", generatedId);
                }
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}