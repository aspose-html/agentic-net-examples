// Select all <image> elements using QuerySelectorAll, update href attributes to new URLs, and save to imageupdate.svg.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.svg";
            string outputPath = "imageupdate.svg";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200"">
  <image href=""old1.png"" x=""0"" y=""0"" width=""100"" height=""100""/>
  <image href=""old2.png"" x=""100"" y=""0"" width=""100"" height=""100""/>
</svg>";
                System.IO.File.WriteAllText(inputPath, svgContent);
            }

            // Load the SVG document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all <image> elements
            var svgElements = document.QuerySelectorAll("image");

            // Update href attributes
            for (int i = 0; i < svgElements.Length; i++)
            {
                Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgElements[i];
                string newUrl = $"https://example.com/newimage{i + 1}.png";
                svgElement.SetAttribute("href", newUrl);
            }

            // Save the modified SVG
            document.Save(outputPath);
            System.Console.WriteLine($"Updated SVG saved to {outputPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}