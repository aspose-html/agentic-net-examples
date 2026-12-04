// Ensure every element has a unique ID by generating missing IDs based on tag names.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div><p>Hello</p><span>World</span></div></body></html>";

            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var elements = document.QuerySelectorAll("*");

            var counters = new Dictionary<string, int>();

            foreach (var node in elements)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element == null)
                    continue;

                string id = element.GetAttribute("id");
                if (string.IsNullOrEmpty(id))
                {
                    string tag = element.TagName.ToLowerInvariant();
                    int count = counters.ContainsKey(tag) ? counters[tag] + 1 : 1;
                    counters[tag] = count;
                    string newId = $"{tag}-{count}";
                    element.SetAttribute("id", newId);
                }
            }

            document.Save("output.html");
            Console.WriteLine("Processed HTML saved to output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}