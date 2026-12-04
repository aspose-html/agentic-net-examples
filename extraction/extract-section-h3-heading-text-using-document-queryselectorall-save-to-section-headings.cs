// Extract section heading text from "section h3" using document.QuerySelectorAll('section h3') and save to section_headings.txt.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string inputHtmlPath = "input.html";
            string outputTxtPath = "section_headings.txt";

            // Ensure a sample input file exists
            if (!File.Exists(inputHtmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<section>
    <h3>First Heading</h3>
    <p>Some content.</p>
    <h3>Second Heading</h3>
</section>
<section>
    <h3>Third Heading</h3>
</section>
</body>
</html>";
                File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputHtmlPath);

            // Select all <section h3> elements
            Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll("section h3");

            // Collect heading texts
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < headings.Length; i++)
            {
                HTMLElement element = (HTMLElement)headings[i];
                string text = element.TextContent.Trim();
                sb.AppendLine(text);
            }

            // Save to output file
            File.WriteAllText(outputTxtPath, sb.ToString());

            Console.WriteLine("Section headings extracted to: " + outputTxtPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}