// Generate an HTML image gallery using data-index values and insert before footer, then save HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a footer placeholder
            string htmlContent = "<!DOCTYPE html><html><head><title>Image Gallery</title></head><body><footer>Footer</footer></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Sample image URLs
            string[] imageUrls = new string[]
            {
                "https://example.com/images/img1.jpg",
                "https://example.com/images/img2.jpg",
                "https://example.com/images/img3.jpg"
            };

            // Locate the footer element
            var footers = document.GetElementsByTagName("footer");
            if (footers.Length == 0)
                throw new InvalidOperationException("Footer element not found.");

            var footer = footers[0];
            var parentNode = footer.ParentNode;

            // Insert images before the footer with data-index attributes
            for (int i = 0; i < imageUrls.Length; i++)
            {
                var img = document.CreateElement("img");
                img.SetAttribute("src", imageUrls[i]);
                img.SetAttribute("data-index", i.ToString());
                parentNode.InsertBefore(img, footer);
            }

            // Save the modified HTML
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            string outputPath = "gallery.html";
            document.Save(outputPath, saveOptions);

            Console.WriteLine($"Gallery HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}