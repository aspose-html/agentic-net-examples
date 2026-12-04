// Load supplied local HTML, create an SVG-namespace svg graphic after a selected paragraph using CreateElementNS, and save HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><p id='target'>Hello</p></body></html>");
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find the target paragraph
            Element targetParagraph = document.QuerySelector("#target") as Element;
            if (targetParagraph == null)
            {
                Console.WriteLine("Target paragraph not found.");
                return;
            }

            // Create an SVG element using the SVG namespace
            string svgNamespace = "http://www.w3.org/2000/svg";
            Element svgElement = document.CreateElementNS(svgNamespace, "svg") as Element;
            svgElement.SetAttribute("width", "100");
            svgElement.SetAttribute("height", "100");

            // Add SVG markup (a red circle)
            HTMLElement svgHtml = svgElement as HTMLElement;
            svgHtml.InnerHTML = "<circle cx='50' cy='50' r='40' fill='red' />";

            // Insert the SVG after the target paragraph
            Node parent = targetParagraph.ParentNode;
            parent.InsertBefore(svgElement, targetParagraph.NextSibling);

            // Save the modified HTML
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}