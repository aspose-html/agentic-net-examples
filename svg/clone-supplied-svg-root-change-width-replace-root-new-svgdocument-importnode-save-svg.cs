// Clone a supplied SVG root, change its width, replace the root in a new SVGDocument through ImportNode, and save SVG.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
            string outputPath = "output.svg";

            // Load the original SVG document
            var originalDoc = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank");

            // Get the root element
            var originalRoot = originalDoc.DocumentElement;

            // Clone the root element
            var clonedRoot = (Aspose.Html.Dom.Element)originalRoot.CloneNode(true);

            // Change the width attribute of the cloned root
            clonedRoot.SetAttribute("width", "200");

            // Create a new empty SVG document
            var newDoc = new Aspose.Html.Dom.Svg.SVGDocument("about:blank");

            // Import the cloned node into the new document
            var importedNode = newDoc.ImportNode(clonedRoot, true);

            // Append the imported node as the root of the new document
            newDoc.AppendChild(importedNode);

            // Save the new SVG document
            newDoc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}