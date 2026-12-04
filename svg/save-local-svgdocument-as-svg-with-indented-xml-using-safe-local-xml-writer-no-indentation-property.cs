// Save a local SVGDocument as SVG and indent its XML through a safe local XML writer, without assigning an indentation property to SVGSaveOptions.

using System;
using System.IO;
using System.Xml;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string inputPath = "input.svg";
            string intermediatePath = "intermediate.svg";
            string outputPath = "output.svg";

            // Sample SVG content
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><circle cx='50' cy='50' r='40' stroke='green' stroke-width='4' fill='yellow' /></svg>";

            // Write sample SVG to input file
            File.WriteAllText(inputPath, svgContent);

            // Load SVG document
            var svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);

            // Save the SVG document to an intermediate file (raw, non‑indented)
            svgDoc.Save(intermediatePath);

            // Load the intermediate SVG into an XmlDocument
            var xmlDoc = new XmlDocument();
            xmlDoc.Load(intermediatePath);

            // Prepare XML writer with indentation
            var settings = new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "  ",
                NewLineOnAttributes = false
            };

            // Write indented XML to the final output file
            using (XmlWriter writer = XmlWriter.Create(outputPath, settings))
            {
                xmlDoc.WriteContentTo(writer);
            }

            Console.WriteLine($"Indented SVG saved to: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}