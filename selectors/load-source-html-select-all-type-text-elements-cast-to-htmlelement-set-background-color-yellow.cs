// Load source.html, select all [type='text'] elements with QuerySelectorAll("[type='text']"), cast each match to HTMLElement and set Style.BackgroundColor to yellow, and save to style_type_text_yellow.html.

using System;
using System.IO;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_type_text_yellow.html";

            // Create a minimal source.html if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                                    "<input type='text' value='Sample Text'/>" +
                                    "<input type='password'/>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all elements with type='text'
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("[type='text']");

            // Set background color to yellow for each matched element
            foreach (var node in nodeList)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.Style.BackgroundColor = "yellow";
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}