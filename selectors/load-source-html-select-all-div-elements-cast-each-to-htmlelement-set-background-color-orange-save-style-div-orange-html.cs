// Load source.html, select all div elements with QuerySelectorAll("div"), cast each match to HTMLElement and set Style.BackgroundColor to orange, and save to style_div_orange.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_div_orange.html";

            // Create a minimal source file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><div>First div</div><div>Second div</div><p>Paragraph</p></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all div elements
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("div");

            // Set background color to orange for each div
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "orange";
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}