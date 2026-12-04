// Detect duplicate meta tags and retain only the first occurrence to avoid conflicts.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with duplicate meta tags
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta name=""description"" content=""First description."">
    <meta name=""keywords"" content=""sample, test"">
    <meta name=""description"" content=""Duplicate description."">
    <meta http-equiv=""Content-Type"" content=""text/html; charset=UTF-8"">
    <meta http-equiv=""Content-Type"" content=""duplicate charset"">
</head>
<body>
    <p>Hello, world!</p>
</body>
</html>";

            // Load HTML document from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all meta elements
            HTMLCollection metaElements = document.GetElementsByTagName("meta");

            // Track seen meta identifiers (name or http-equiv)
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Iterate backwards to safely remove duplicates while iterating
            for (int i = metaElements.Length - 1; i >= 0; i--)
            {
                Element meta = (Element)metaElements[i];
                string nameAttr = meta.GetAttribute("name");
                string httpEquivAttr = meta.GetAttribute("http-equiv");
                string key = !string.IsNullOrEmpty(nameAttr) ? $"name:{nameAttr}" :
                             !string.IsNullOrEmpty(httpEquivAttr) ? $"http-equiv:{httpEquivAttr}" :
                             Guid.NewGuid().ToString(); // fallback unique key

                if (!seen.Add(key))
                {
                    // Duplicate found – remove from DOM
                    Node parent = meta.ParentNode;
                    if (parent != null)
                    {
                        parent.RemoveChild(meta);
                    }
                }
            }

            // Define output path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");

            // Save the cleaned document
            document.Save(outputPath);

            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}