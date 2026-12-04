// Create SVG metadata with an SVG-namespace metadata element and a namespace-qualified Dublin Core title, then save the SVGDocument.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.svg";
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"></svg>";

            using (Aspose.Html.Dom.Svg.SVGDocument doc = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, ""))
            {
                // Get the root <svg> element
                Aspose.Html.Dom.Element root = doc.DocumentElement;

                // Create <metadata> element in SVG namespace
                Aspose.Html.Dom.Element metadata = doc.CreateElementNS("http://www.w3.org/2000/svg", "metadata");
                // Declare Dublin Core namespace on metadata element
                metadata.SetAttribute("xmlns:dc", "http://purl.org/dc/elements/1.1/");

                // Create <dc:title> element in Dublin Core namespace
                Aspose.Html.Dom.Element dcTitle = doc.CreateElementNS("http://purl.org/dc/elements/1.1/", "dc:title");
                dcTitle.AppendChild(doc.CreateTextNode("Sample SVG Title"));

                // Assemble the metadata
                metadata.AppendChild(dcTitle);
                root.AppendChild(metadata);

                // Save the SVG document
                doc.Save(outputPath);
            }

            Console.WriteLine("SVG document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}