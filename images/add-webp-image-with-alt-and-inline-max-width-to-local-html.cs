// In supplied local HTML, add a WebP image using an <img> tag, set alt text, and apply inline max-width style and save the updated HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "input.html";
            string outputPath = "output.html";

            // Load the existing HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Create a new <img> element
            Aspose.Html.Dom.Element element = document.CreateElement("img");
            Aspose.Html.HTMLImageElement img = (Aspose.Html.HTMLImageElement)element;

            // Set image attributes
            img.Src = "image.webp";
            img.Alt = "Sample WebP Image";
            img.SetAttribute("style", "max-width:100%;");

            // Append the image to the body
            body.AppendChild(img);

            // Save the updated HTML document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}