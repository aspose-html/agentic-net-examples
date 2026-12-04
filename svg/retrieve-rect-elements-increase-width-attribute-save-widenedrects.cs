// Retrieve all <rect> elements via GetElementsByTagName, increase width attribute, and save to widenedrects.svg.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path
            string svgPath = "sample.svg";
            // Output SVG file path
            string outputPath = "widenedrects.svg";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string sampleSvg = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""100"">
  <rect x=""10"" y=""10"" width=""50"" height=""30"" fill=""blue"" />
  <rect x=""70"" y=""10"" width=""80"" height=""30"" fill=""green"" />
</svg>";
                File.WriteAllText(svgPath, sampleSvg);
            }

            // Load the SVG document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(svgPath);

            // Retrieve all <rect> elements
            Aspose.Html.Collections.HTMLCollection rects = document.GetElementsByTagName("rect");

            // Increase the width attribute of each <rect>
            for (int i = 0; i < rects.Length; i++)
            {
                Aspose.Html.HTMLElement rect = (Aspose.Html.HTMLElement)rects[i];
                string widthValue = rect.GetAttribute("width");
                double width = 0;
                if (!double.TryParse(widthValue, out width))
                {
                    width = 0;
                }
                // Increase width by 20 units (adjust as needed)
                double newWidth = width + 20;
                rect.SetAttribute("width", newWidth.ToString());
            }

            // Save the modified SVG
            document.Save(outputPath);
            Console.WriteLine($"Modified SVG saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}