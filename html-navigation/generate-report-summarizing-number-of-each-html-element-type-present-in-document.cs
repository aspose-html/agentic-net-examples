// Generate a report summarizing the number of each HTML element type present in the document.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><head><title>Sample</title></head><body><div><p>Hello</p><a href='https://example.com'>Link</a></div><ul><li>Item1</li><li>Item2</li></ul></body></html>";

            // Load HTML document from string
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Get all elements in the document
                HTMLCollection allElements = document.GetElementsByTagName("*");

                // Dictionary to hold element tag counts
                Dictionary<string, int> elementCounts = new Dictionary<string, int>();

                for (int i = 0; i < allElements.Length; i++)
                {
                    HTMLElement element = allElements[i] as HTMLElement;
                    if (element != null)
                    {
                        string tagName = element.TagName;
                        if (elementCounts.ContainsKey(tagName))
                            elementCounts[tagName]++;
                        else
                            elementCounts[tagName] = 1;
                    }
                }

                // Output the summary report
                Console.WriteLine("HTML Element Summary:");
                foreach (KeyValuePair<string, int> kvp in elementCounts)
                {
                    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}