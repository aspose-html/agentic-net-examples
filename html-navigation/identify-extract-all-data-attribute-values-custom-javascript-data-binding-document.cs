// Identify and extract all data‑attribute values for custom JavaScript data binding in the document.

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
            // Prepare sample input file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <div id='item1' data-id='123' data-name='ItemOne'>Content 1</div>
    <span data-info='extra' class='label'>Label</span>
    <p>No data attribute here</p>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get all elements in the document
            HTMLCollection allElements = document.GetElementsByTagName("*");

            // Iterate over each element and extract data-attribute values
            for (int i = 0; i < allElements.Length; i++)
            {
                Element element = (Element)allElements[i];
                // Access the element's attributes collection
                var attributes = element.Attributes;
                for (int j = 0; j < attributes.Length; j++)
                {
                    // Each attribute is an Attr node
                    Attr attr = (Attr)attributes[j];
                    string attrName = attr.Name;
                    if (attrName.StartsWith("data-"))
                    {
                        string attrValue = element.GetAttribute(attrName);
                        Console.WriteLine($"{attrName} = {attrValue}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}