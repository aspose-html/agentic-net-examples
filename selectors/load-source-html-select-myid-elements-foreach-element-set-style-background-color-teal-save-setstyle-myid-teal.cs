// Load source.html, select all #myId elements with QuerySelectorAll("#myId"), foreach element set attribute style to "background-color:teal;", and save to setstyle_myId_teal.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_myId_teal.html";

            // Create a minimal source.html if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<div id=""myId"">Content</div>
<div id=""myId"">Another</div>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all elements with id="myId"
            var elements = document.QuerySelectorAll("#myId");

            // Set background color to teal for each selected element
            foreach (Aspose.Html.Dom.Node node in elements)
            {
                var element = (Aspose.Html.HTMLElement)node;
                element.Style.BackgroundColor = "teal";
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}