// Select an element with class "border" via QuerySelector, clear its stroke attribute, and save to borderremoved.svg.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal SVG file with an element that has class "border"
            string svgPath = "sample.svg";
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>" +
                                "<rect class='border' x='10' y='10' width='80' height='80' stroke='black' fill='none'/>" +
                                "</svg>";
            File.WriteAllText(svgPath, svgContent);

            // Load the SVG content into an HTMLDocument (using the two‑argument constructor)
            var document = new Aspose.Html.HTMLDocument(svgContent, "about:blank");

            // Select the element with class "border"
            Aspose.Html.Dom.Element element = document.QuerySelector(".border");
            if (element != null)
            {
                // Clear the stroke attribute
                element.SetAttribute("stroke", "");
            }

            // Save the modified document to a new SVG file
            string outputPath = "borderremoved.svg";
            document.Save(outputPath);

            Console.WriteLine("Modified SVG saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}