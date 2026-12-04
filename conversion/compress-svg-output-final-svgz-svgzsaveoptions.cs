// Compress the SVG output by saving to final.svgz with SVGZSaveOptions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample SVG content
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
            // Temporary SVG file path
            string tempSvgPath = "temp.svg";
            // Base URI for the document
            Aspose.Html.Url baseUri = new Aspose.Html.Url("about:blank");
            // Load SVG content into an HTMLDocument
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(svgContent, baseUri);
            // Save the document as a plain SVG file
            document.Save(tempSvgPath);
            // Load the saved SVG as an SVGDocument
            Aspose.Html.Dom.Svg.SVGDocument svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(tempSvgPath);
            // Prepare SVGZ (compressed SVG) save options
            Aspose.Html.Dom.Svg.Saving.SVGZSaveOptions options = new Aspose.Html.Dom.Svg.Saving.SVGZSaveOptions();
            // Output compressed SVGZ file path
            string outputPath = "final.svgz";
            // Save the SVGDocument as compressed SVGZ
            svgDoc.Save(outputPath, options);
            Console.WriteLine("Compressed SVG saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}