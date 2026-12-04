// Load source.html, select all .square2 elements with QuerySelectorAll(".square2"), foreach element set attribute style to "background-color:blue;", and save to setstyle_square2_blue.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_square2_blue.html";

            // Create a minimal source file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><div class='square2'>Sample</div></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all elements with class 'square2'
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".square2");

            // Set background color to blue for each selected element
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "blue";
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