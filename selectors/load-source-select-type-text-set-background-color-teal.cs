// Load source.html, select all [type='text'] elements with QuerySelectorAll("[type='text']"), foreach element set attribute style to "background-color:teal;", and save to setstyle_type_text_teal.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_type_text_teal.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <input type='text' value='First' />
    <input type='password' />
    <input type='text' value='Second' />
    <div>Some other content</div>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all elements with type='text'
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("[type='text']");

            // Set the style attribute for each selected element
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.SetAttribute("style", "background-color:teal;");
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