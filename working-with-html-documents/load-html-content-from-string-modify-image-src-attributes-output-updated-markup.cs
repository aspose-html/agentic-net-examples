// Load HTML content from a string, modify image src attributes, and output the updated markup.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><img src=\"old1.png\"/><img src=\"old2.jpg\"/></body></html>";

            // Load HTML from string using two-argument constructor (content, baseUri)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Iterate over all <img> elements and modify their src attributes
            Aspose.Html.Collections.HTMLCollection images = document.Images;
            for (int i = 0; i < images.Length; i++)
            {
                var img = (Aspose.Html.HTMLImageElement)images[i];
                string originalSrc = img.GetAttribute("src");
                string newSrc = "new_" + originalSrc;
                img.SetAttribute("src", newSrc);
            }

            // Save the updated markup to a file
            string outputPath = "updated.html";
            document.Save(outputPath);

            Console.WriteLine("Updated HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}