// Select all table elements via QuerySelectorAll, add border attribute set to 1, and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal HTML file with a table if it doesn't exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<table><tr><td>Cell 1</td></tr></table>
<table><tr><td>Cell 2</td></tr></table>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all table elements
            Aspose.Html.Collections.NodeList tables = document.QuerySelectorAll("table");

            // Add border attribute to each table
            for (int i = 0; i < tables.Length; i++)
            {
                Element table = (Element)tables[i];
                table.SetAttribute("border", "1");
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}