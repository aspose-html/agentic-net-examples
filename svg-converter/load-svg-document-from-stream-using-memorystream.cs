// Load an SVG document from a stream using a MemoryStream.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><circle cx='50' cy='50' r='40' stroke='green' stroke-width='4' fill='yellow' /></svg>";
            byte[] svgBytes = Encoding.UTF8.GetBytes(svgContent);
            using (MemoryStream memoryStream = new MemoryStream(svgBytes))
            {
                // Load SVG document from the memory stream
                var svgDocument = new Aspose.Html.Dom.Svg.SVGDocument(memoryStream, "about:blank");
                
                // Save the loaded SVG to verify successful loading
                string outputPath = "loaded.svg";
                svgDocument.Save(outputPath);
                Console.WriteLine($"SVG document loaded and saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}