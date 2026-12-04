// Filter the <img> collection to keep only elements whose src attribute ends with ".svg".

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "input.html";
            string outputPath = "output.html";

            // Load the HTML document from a file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Select all <img> elements
            var images = document.QuerySelectorAll("img");

            // Iterate backwards to safely remove non‑SVG images
            for (int i = images.Length - 1; i >= 0; i--)
            {
                Aspose.Html.HTMLElement img = (Aspose.Html.HTMLElement)images[i];
                string src = img.GetAttribute("src") ?? string.Empty;

                if (!src.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
                {
                    // Remove the <img> element that does not reference an SVG
                    img.ParentNode.RemoveChild(img);
                }
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}