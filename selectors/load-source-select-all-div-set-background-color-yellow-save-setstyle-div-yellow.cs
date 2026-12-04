// Load source.html, select all div elements with QuerySelectorAll("div"), foreach element set attribute style to "background-color:yellow;", and save to setstyle_div_yellow.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_div_yellow.html";

            // Create a minimal source.html if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div>First div</div><p>Paragraph</p><div>Second div</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all <div> elements
            var elements = document.QuerySelectorAll("div");

            // Set style attribute for each <div>
            foreach (Aspose.Html.Dom.Node node in elements)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.SetAttribute("style", "background-color:yellow;");
                }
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