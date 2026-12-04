// Extract header title text from "header h1" using document.QuerySelectorAll('header h1') and save to header_title.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a header h1 element
            string htmlContent = "<!DOCTYPE html><html><head><title>Example</title></head><body><header><h1>Sample Header Title</h1></header></body></html>";

            // Load the HTML content into an Aspose.HTML document
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all <header h1> elements
            Aspose.Html.Collections.NodeList headings = document.QuerySelectorAll("header h1");

            string headerTitle = string.Empty;
            if (headings != null && headings.Length > 0)
            {
                // Get the first matching element and extract its text
                var element = (Aspose.Html.HTMLElement)headings[0];
                headerTitle = element.TextContent.Trim();
            }

            // Save the extracted title to a text file
            string outputPath = "header_title.txt";
            File.WriteAllText(outputPath, headerTitle);

            Console.WriteLine($"Header title saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}