// Rewind a supplied SVG markup stream before constructing SVGDocument, then save the parsed SVG locally.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><circle cx='50' cy='50' r='40' stroke='green' stroke-width='4' fill='yellow' /></svg>";
            byte[] svgBytes = Encoding.UTF8.GetBytes(svgContent);
            using (MemoryStream svgStream = new MemoryStream(svgBytes))
            {
                // Rewind the stream before constructing SVGDocument
                svgStream.Position = 0;
                using (Aspose.Html.Dom.Svg.SVGDocument svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(svgStream, "about:blank"))
                {
                    string outputPath = "output.svg";
                    svgDoc.Save(outputPath);
                    Console.WriteLine("SVG saved to " + outputPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}