// Import a <clipPath> node from another document, attach to root, and save as clipped.svg.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define file paths
            string sourcePath = "source.svg";
            string outputPath = "clipped.svg";

            // Create a minimal source SVG file with a <clipPath> element if it doesn't exist
            if (!File.Exists(sourcePath))
            {
                string sourceSvgContent = "<svg xmlns='http://www.w3.org/2000/svg'><defs><clipPath id='myClip'><circle cx='50' cy='50' r='40'/></clipPath></defs></svg>";
                File.WriteAllText(sourcePath, sourceSvgContent);
            }

            // Load the source SVG document containing the clipPath
            var sourceDoc = new Aspose.Html.Dom.Svg.SVGDocument(sourcePath, "");

            // Create a new empty SVG document (using inline content)
            string emptySvgContent = "<svg xmlns='http://www.w3.org/2000/svg'></svg>";
            var targetDoc = new Aspose.Html.Dom.Svg.SVGDocument(emptySvgContent, "about:blank");

            // Retrieve the first <clipPath> node from the source document
            var clipPathNode = sourceDoc.GetElementsByTagName("clipPath")[0];

            // Import the clipPath node into the target document
            var importedNode = targetDoc.ImportNode(clipPathNode, true);

            // Append the imported clipPath to the root <svg> element of the target document
            targetDoc.DocumentElement.AppendChild(importedNode);

            // Save the resulting SVG document
            targetDoc.Save(outputPath);

            Console.WriteLine("Clipped SVG saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}