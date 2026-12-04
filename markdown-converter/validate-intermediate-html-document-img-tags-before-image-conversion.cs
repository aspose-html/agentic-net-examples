// Validate that the intermediate HTMLDocument contains expected <img> tags before converting to image formats.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with <img> tags
            string htmlContent = "<html><body><h1>Sample</h1><img src='image1.png'/><img src='image2.jpg'/></body></html>";
            string baseUri = "about:blank";

            // Load HTML into a document (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Validate that <img> tags exist
            var images = document.GetElementsByTagName("img");
            if (images == null || images.Length == 0)
            {
                throw new InvalidOperationException("No <img> tags found in the HTML document.");
            }

            // Optional: further validation of each <img> element
            for (int i = 0; i < images.Length; i++)
            {
                var img = (Aspose.Html.HTMLImageElement)images[i];
                if (string.IsNullOrWhiteSpace(img.Src))
                {
                    throw new InvalidOperationException($"Image at index {i} does not have a valid src attribute.");
                }
            }

            // Convert to JPEG
            var jpegOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            string jpegOutputPath = "output.jpg";
            Aspose.Html.Converters.Converter.ConvertHTML(document, jpegOptions, jpegOutputPath);
            Console.WriteLine($"JPEG image saved to: {jpegOutputPath}");

            // Convert to GIF
            var gifOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            string gifOutputPath = "output.gif";
            Aspose.Html.Converters.Converter.ConvertHTML(document, gifOptions, gifOutputPath);
            Console.WriteLine($"GIF image saved to: {gifOutputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}