// Select paragraphs with data-id attribute, increment numeric part by 10, and save the modified file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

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
<head><title>Sample</title></head>
<body>
<p data-id=""5"">First paragraph.</p>
<p>No data-id here.</p>
<p data-id=""12"">Second paragraph.</p>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get all <p> elements
            HTMLCollection paragraphs = document.GetElementsByTagName("p");

            // Iterate and modify data-id attributes
            for (int i = 0; i < paragraphs.Length; i++)
            {
                Node node = paragraphs[i];
                if (node is Element element && element.HasAttribute("data-id"))
                {
                    string attrValue = element.GetAttribute("data-id");
                    if (int.TryParse(attrValue, out int numeric))
                    {
                        int newValue = numeric + 10;
                        element.SetAttribute("data-id", newValue.ToString());
                    }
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