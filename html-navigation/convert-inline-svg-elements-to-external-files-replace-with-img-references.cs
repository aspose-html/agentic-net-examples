// Convert inline SVG elements to external files and replace them with <img> references.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with inline SVG
            string htmlContent = "<html><body><h1>Sample</h1><svg width=\"100\" height=\"100\"><circle cx=\"50\" cy=\"50\" r=\"40\" stroke=\"green\" stroke-width=\"4\" fill=\"yellow\" /></svg></body></html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find all inline SVG elements
            var svgElements = document.QuerySelectorAll("svg");
            for (int i = 0; i < svgElements.Length; i++)
            {
                var svgElement = (Aspose.Html.HTMLElement)svgElements[i];
                string svgMarkup = svgElement.OuterHTML;

                // Define output image file path
                string imagePath = $"svg_image_{i}.png";

                // Convert SVG markup to PNG image
                var options = new Aspose.Html.Saving.ImageSaveOptions();
                Aspose.Html.Converters.Converter.ConvertSVG(svgMarkup, "about:blank", options, imagePath);

                // Create <img> element referencing the generated image
                var imgElement = document.CreateElement("img");
                imgElement.SetAttribute("src", imagePath);

                // Replace the original <svg> with the new <img>
                svgElement.ParentNode.ReplaceChild(imgElement, svgElement);
            }

            // Save the modified HTML document
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Processing completed. Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}