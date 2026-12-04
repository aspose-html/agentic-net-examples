// Update specific fields within the YAML front‑matter, such as title or date, programmatically.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string url = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file with YAML front‑matter if it does not exist
            if (!File.Exists(url))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <title>Old Title</title>
</head>
<body>
    <script id=""front-matter"" type=""application/x-yaml"">
title: Old Title
date: 2020-01-01
    </script>
    <h1>Hello World</h1>
</body>
</html>";
                File.WriteAllText(url, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url);

            // Update the <title> element
            document.Title = "New Title";

            // Locate the YAML front‑matter script element
            Aspose.Html.Dom.Element element = document.QuerySelector("#front-matter");
            Aspose.Html.HTMLElement frontMatter = element as Aspose.Html.HTMLElement;

            if (frontMatter != null)
            {
                // Replace the YAML content
                frontMatter.InnerHTML = @"title: New Title
date: 2023-12-31";
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Document processed and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}