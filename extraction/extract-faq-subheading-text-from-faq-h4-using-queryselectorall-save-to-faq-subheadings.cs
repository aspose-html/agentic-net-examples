// Extract FAQ subheading text from ".faq h4" using document.QuerySelectorAll('.faq h4') and save to faq_subheadings.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "faq_subheadings.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample FAQ</title></head>
<body>
<div class='faq'>
    <h4>What is Aspose?</h4>
    <p>Aspose provides APIs for file formats.</p>
    <h4>How to use Aspose.HTML?</h4>
    <p>Refer to the documentation.</p>
</div>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Select all FAQ subheadings
            Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll(".faq h4");

            // Collect text contents
            List<string> lines = new List<string>();
            for (int i = 0; i < headings.Length; i++)
            {
                HTMLElement element = (HTMLElement)headings[i];
                string text = element.TextContent.Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    lines.Add(text);
                }
            }

            // Save the extracted subheadings to a text file
            File.WriteAllLines(outputPath, lines);

            Console.WriteLine($"Extracted {lines.Count} FAQ subheadings to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}