// Open page.html, set loading='lazy' on all img elements, and save images_lazy.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string htmlPath = "page.html";
            string outputPath = "images_lazy.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body>" +
                                    "<img src=\"image1.png\">" +
                                    "<img src=\"image2.jpg\">" +
                                    "</body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Set loading='lazy' on each image element
            foreach (Aspose.Html.Dom.Element img in images)
            {
                img.SetAttribute("loading", "lazy");
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}