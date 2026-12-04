// Load an HTML file, evaluate XPathResultType.Any expression "//audio/source/@src" XPath, collect audio source URLs, and save.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file path
            string inputPath = "sample.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><audio><source src=\"audio1.mp3\"/><source src=\"audio2.ogg\"/></audio></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument doc = new HTMLDocument(inputPath);

            // Evaluate XPath to select all @src attributes of <source> inside <audio>
            IXPathResult result = doc.Evaluate(
                "//audio/source/@src",
                doc,
                doc.CreateNSResolver(doc),
                XPathResultType.Any,
                null);

            // Collect the URLs
            List<string> audioUrls = new List<string>();
            Node node;
            while ((node = result.IterateNext()) != null)
            {
                string src = node.NodeValue;
                audioUrls.Add(src);
                Console.WriteLine(src);
            }

            // Save the collected URLs to a text file
            string outputPath = "audio_sources.txt";
            File.WriteAllLines(outputPath, audioUrls);
            Console.WriteLine($"Audio source URLs saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}