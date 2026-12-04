// Move a script element from the head to the end of the body to improve page loading.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
    <script src=""sample.js""></script>
</head>
<body>
    <h1>Hello World</h1>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Configure behavior to allow script processing
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts;

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, config);

            // Get the <head> and <body> elements
            Aspose.Html.HTMLElement head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body")[0];

            if (head != null && body != null)
            {
                // Collect all <script> elements
                Aspose.Html.Collections.HTMLCollection scriptElements = document.GetElementsByTagName("script");

                // Move each script from head to the end of body
                for (int i = 0; i < scriptElements.Length; i++)
                {
                    Aspose.Html.Dom.Element script = (Aspose.Html.Dom.Element)scriptElements[i];
                    // Check if the script's parent is the head element
                    if (script.ParentNode == head)
                    {
                        // Remove from head and append to body
                        head.RemoveChild(script);
                        body.AppendChild(script);
                    }
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Script elements moved and document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}