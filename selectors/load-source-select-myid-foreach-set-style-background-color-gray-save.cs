// Load source.html, select all #myId elements with QuerySelectorAll("#myId"), foreach element set attribute style to "background-color:gray;", and save to setstyle_myId_gray.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_myId_gray.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><div id=\"myId\">Sample</div></body></html>");
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all elements with id="myId"
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("#myId");

            // Set background color to gray for each matched element
            foreach (Aspose.Html.Dom.Node node in elements)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.Style.BackgroundColor = "gray";
                }
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}