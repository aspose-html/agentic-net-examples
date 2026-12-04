// Export the Attributes collection of the first input element to a text file.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><body><input type=\"text\" name=\"username\" value=\"test\" data-custom=\"123\" /></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            Aspose.Html.Dom.Element element = document.QuerySelector("input");
            if (element == null)
            {
                Console.WriteLine("No input element found.");
                return;
            }

            var attributes = element.Attributes;
            var lines = new List<string>();
            for (int i = 0; i < attributes.Length; i++)
            {
                var attr = attributes[i];
                lines.Add($"{attr.Name}=\"{attr.Value}\"");
            }

            string outputPath = "attributes.txt";
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Attributes exported to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}