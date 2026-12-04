// Add caption DIVs before each image in Images collection and save as images_captioned.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with images
            string htmlContent = "<html><body>" +
                                 "<p>First paragraph.</p>" +
                                 "<img src='https://example.com/image1.png' alt='Image 1' />" +
                                 "<p>Second paragraph.</p>" +
                                 "<img src='https://example.com/image2.png' alt='Image 2' />" +
                                 "</body></html>";

            // Output file path
            string outputPath = "images_captioned.html";

            // Load HTML from string (use two-argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all image elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Iterate over images and insert caption DIV before each
            foreach (Aspose.Html.Dom.Element node in images)
            {
                var img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    // Create caption DIV
                    var captionDiv = (Aspose.Html.HTMLElement)document.CreateElement("div");

                    // Use alt attribute as caption text if available
                    string alt = img.GetAttribute("alt");
                    string captionText = string.IsNullOrWhiteSpace(alt) ? "Image" : alt;
                    captionDiv.InnerHTML = captionText;

                    // Insert caption before the image
                    img.ParentNode.InsertBefore(captionDiv, img);
                }
            }

            // Save the modified document
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save(outputPath, saveOptions);

            Console.WriteLine("Document saved successfully to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}