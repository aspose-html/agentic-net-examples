// Read the DocumentElement tag name of a loaded SVGDocument and write it to tagname.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "sample.svg";
            if (!File.Exists(svgPath))
            {
                string minimalSvg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"></svg>";
                File.WriteAllText(svgPath, minimalSvg);
            }

            var svgDoc = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);
            string tagName = svgDoc.DocumentElement.TagName;
            File.WriteAllText("tagname.txt", tagName);
            Console.WriteLine($"Tag name: {tagName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}