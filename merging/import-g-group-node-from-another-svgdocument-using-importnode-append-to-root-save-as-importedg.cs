// Import a <g> group node from another SVGDocument using ImportNode, append to root, then save to importedg.svg.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "source.svg";
            string outputPath = "importedg.svg";

            // Create a minimal source SVG file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string sourceContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><g id=\"myGroup\"><rect x=\"10\" y=\"10\" width=\"50\" height=\"50\" fill=\"red\"/></g></svg>";
                File.WriteAllText(sourcePath, sourceContent);
            }

            // Load the source SVG document
            using (var sourceDoc = new Aspose.Html.Dom.Svg.SVGDocument(sourcePath, ""))
            {
                // Create a target SVG document with an empty root <svg> element
                string targetContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"></svg>";
                using (var targetDoc = new Aspose.Html.Dom.Svg.SVGDocument(targetContent, ""))
                {
                    // Retrieve the first <g> element from the source document
                    var gCollection = sourceDoc.GetElementsByTagName("g");
                    if (gCollection.Length == 0)
                        throw new Exception("No <g> element found in the source SVG.");

                    var gNode = gCollection[0];

                    // Import the <g> node into the target document
                    var importedNode = targetDoc.ImportNode(gNode, true);

                    // Append the imported node to the root <svg> element
                    targetDoc.DocumentElement.AppendChild(importedNode);

                    // Save the resulting SVG document
                    targetDoc.Save(outputPath);
                }
            }

            Console.WriteLine("SVG saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}