// In supplied local HTML, insert an <img> element with width and height attributes both set to 200 pixels for a square image and save the updated HTML.

using System;
using System.IO;

namespace AsposeHtmlInsertImageExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Define input and output paths
                string htmlPath = "input.html";
                string outputPath = "output.html";

                // Create a minimal HTML file if it does not exist
                if (!File.Exists(htmlPath))
                {
                    File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>");
                }

                // Load the HTML document
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

                // Get the body element
                Aspose.Html.HTMLElement body = document.Body;

                // Create an <img> element
                Aspose.Html.Dom.Element img = document.CreateElement("img");
                img.SetAttribute("src", "image.png");
                img.SetAttribute("width", "200");
                img.SetAttribute("height", "200");
                img.SetAttribute("alt", "Sample Image");

                // Append the image to the body
                body.AppendChild(img);

                // Save the updated HTML
                document.Save(outputPath);
            }
            catch (System.Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}