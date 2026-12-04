// Load a local HTML document, remove a script element by ID using GetElementById and RemoveChild, and write the remaining script count to a report.

using System;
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
            string inputPath = "sample.html";
            string reportPath = "report.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
    <script id=""removeMe"">console.log('This will be removed');</script>
    <script>console.log('This stays');</script>
</head>
<body>
    <h1>Hello World</h1>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Remove script element by ID
            Element scriptToRemove = document.GetElementById("removeMe");
            if (scriptToRemove != null && scriptToRemove.ParentNode != null)
            {
                scriptToRemove.ParentNode.RemoveChild(scriptToRemove);
            }

            // Get remaining script elements count
            HTMLCollection scripts = document.GetElementsByTagName("script");
            int remainingCount = scripts.Length;

            // Write report
            File.WriteAllText(reportPath, $"Remaining script elements: {remainingCount}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}