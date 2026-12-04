// Extract all CSS class names used in the document and output a frequency histogram.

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
            // Define input HTML file path
            string inputPath = "sample.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
    <style>
        .red { color: red; }
        .blue { color: blue; }
    </style>
</head>
<body>
    <div class=""container red"">Hello</div>
    <p class=""text blue"">World</p>
    <span class=""red"">Again</span>
    <ul class=""list"">
        <li class=""item red"">Item 1</li>
        <li class=""item blue"">Item 2</li>
    </ul>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Select all elements that have a class attribute
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("[class]");

            // Dictionary to hold class name frequencies
            Dictionary<string, int> classFrequency = new Dictionary<string, int>();

            // Iterate over selected elements
            foreach (HTMLElement element in elements)
            {
                string classAttr = element.GetAttribute("class");
                if (string.IsNullOrEmpty(classAttr))
                    continue;

                // Split class attribute value by whitespace
                string[] classes = classAttr.Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string cls in classes)
                {
                    if (classFrequency.ContainsKey(cls))
                        classFrequency[cls] = classFrequency[cls] + 1;
                    else
                        classFrequency[cls] = 1;
                }
            }

            // Output the histogram
            Console.WriteLine("CSS Class Frequency Histogram:");
            foreach (KeyValuePair<string, int> kvp in classFrequency)
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}