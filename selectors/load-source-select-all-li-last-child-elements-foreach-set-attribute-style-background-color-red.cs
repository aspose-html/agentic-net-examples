// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), foreach element set attribute style to "background-color:red;", and save to setstyle_li_last_child_red.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        const string inputPath = "source.html";
        const string outputPath = "setstyle_li_last_child_red.html";

        try
        {
            // Ensure the source file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<ul>
<li>First</li>
<li>Second</li>
<li>Third</li>
</ul>
<ul>
<li>Alpha</li>
<li>Beta</li>
</ul>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all li elements that are the last child of their parent
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("li:last-child");

            // Apply the style attribute to each selected element
            foreach (var node in nodeList)
            {
                var element = node as Aspose.Html.Dom.Element;
                if (element != null)
                {
                    element.SetAttribute("style", "background-color:red;");
                }
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}