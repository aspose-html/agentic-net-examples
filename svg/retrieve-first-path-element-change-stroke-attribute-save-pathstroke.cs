// Retrieve the first <path> element via GetElementsByTagName, change its stroke attribute, and save to pathstroke.svg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100""><path d=""M10 10 L90 90"" stroke=""black""/></svg>";
            var document = new Aspose.Html.Dom.Svg.SVGDocument(svgContent, "about:blank");

            Aspose.Html.Collections.HTMLCollection paths = document.GetElementsByTagName("path");
            if (paths.Length > 0)
            {
                var firstPath = paths[0];
                firstPath.SetAttribute("stroke", "red");
            }

            string outputPath = "pathstroke.svg";
            document.Save(outputPath);
            Console.WriteLine($"Modified SVG saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}