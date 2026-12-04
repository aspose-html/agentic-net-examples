// Include a conditional attribute expression to hide an element when a data flag is false.

using System;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";
            bool showFlag = false; // data flag

            // Create a minimal sample input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                                    "<div data-show=\"true\">Visible Content</div>" +
                                    "<p data-show=\"true\">Another Element</p>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find elements with the custom data-show attribute
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("[data-show]");

            for (int i = 0; i < elements.Length; i++)
            {
                Aspose.Html.Dom.Element el = (Aspose.Html.Dom.Element)elements[i];
                // Conditional attribute expression: hide element when flag is false
                if (!showFlag)
                {
                    el.SetAttribute("style", "display:none");
                }
                else
                {
                    // Ensure element is visible if flag is true
                    el.RemoveAttribute("style");
                }
            }

            document.Save(outputPath);
            Console.WriteLine($"Document processed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}