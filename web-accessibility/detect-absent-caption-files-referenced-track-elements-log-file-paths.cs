// Detect absent caption files referenced by <track> elements and log their file paths.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string logPath = "missing_captions.log";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<video controls>
    <source src=""video.mp4"" type=""video/mp4"">
    <track src=""captions_missing.vtt"" kind=""captions"" srclang=""en"" label=""English"">
</video>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Evaluate XPath to select all <track> elements
            string xpath = "//track";
            IXPathResult result = document.Evaluate(
                xpath,
                document,
                document.CreateNSResolver(document),
                XPathResultType.Any,
                null);

            // Prepare log file
            using (StreamWriter writer = new StreamWriter(logPath, false))
            {
                Node node;
                while ((node = result.IterateNext()) != null)
                {
                    Element element = node as Element;
                    if (element == null)
                        continue;

                    string src = element.GetAttribute("src");
                    if (string.IsNullOrEmpty(src))
                        continue;

                    // Resolve relative paths against the HTML file location
                    string baseDir = Path.GetDirectoryName(Path.GetFullPath(inputPath));
                    string fullPath = Path.Combine(baseDir, src);

                    if (!File.Exists(fullPath))
                    {
                        writer.WriteLine(fullPath);
                        Console.WriteLine($"Missing caption file: {fullPath}");
                    }
                }
            }

            Console.WriteLine("Processing completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}