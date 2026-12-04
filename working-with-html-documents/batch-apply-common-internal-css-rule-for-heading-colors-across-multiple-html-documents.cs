// Batch apply a common internal CSS rule for heading colors across multiple HTML documents.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define sample input and output file paths
            string[] inputFiles = { "sample1.html", "sample2.html" };
            string[] outputFiles = { "modified_sample1.html", "modified_sample2.html" };

            // Create minimal sample HTML files if they do not exist
            for (int i = 0; i < inputFiles.Length; i++)
            {
                if (!File.Exists(inputFiles[i]))
                {
                    string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Heading</h1><p>Paragraph.</p></body></html>";
                    File.WriteAllText(inputFiles[i], sampleContent);
                }
            }

            // CSS rule to apply to all documents
            string cssRule = "h1, h2, h3 { color: red; }";

            // Process each document
            for (int i = 0; i < inputFiles.Length; i++)
            {
                // Load the HTML document from file
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputFiles[i]);

                // Create a <style> element and set its content
                Aspose.Html.Dom.Element style = document.CreateElement("style");
                style.TextContent = cssRule;

                // Get the <head> element and append the style
                Aspose.Html.Collections.HTMLCollection heads = document.GetElementsByTagName("head");
                if (heads.Length > 0)
                {
                    Aspose.Html.Dom.Element head = heads[0];
                    head.AppendChild(style);
                }

                // Save the modified document
                document.Save(outputFiles[i]);
            }

            Console.WriteLine("CSS rule applied to all documents successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}