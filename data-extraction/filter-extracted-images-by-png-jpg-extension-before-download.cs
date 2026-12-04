// Filter extracted images by file extension, such as .png or .jpg, before download.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // URL of the HTML page to process
            string pageUrl = "https://example.com";

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(pageUrl);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Output directory for downloaded images
            string outputDir = "DownloadedImages";
            System.IO.Directory.CreateDirectory(outputDir);

            using (System.Net.Http.HttpClient httpClient = new System.Net.Http.HttpClient())
            {
                for (int i = 0; i < images.Length; i++)
                {
                    Aspose.Html.Dom.Element imgElement = (Aspose.Html.Dom.Element)images[i];
                    string src = imgElement.GetAttribute("src");
                    if (System.String.IsNullOrEmpty(src))
                        continue;

                    // Resolve the image URL against the document's base URI
                    Aspose.Html.Url imageUrl = new Aspose.Html.Url(src, document.BaseURI);
                    string urlString = imageUrl.ToString();

                    // Filter by file extension
                    string extension = System.IO.Path.GetExtension(urlString);
                    if (!extension.Equals(".png", System.StringComparison.OrdinalIgnoreCase) &&
                        !extension.Equals(".jpg", System.StringComparison.OrdinalIgnoreCase) &&
                        !extension.Equals(".jpeg", System.StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    // Download the image bytes
                    byte[] imageBytes = httpClient.GetByteArrayAsync(urlString).GetAwaiter().GetResult();

                    // Determine file name and save path
                    string fileName = System.IO.Path.GetFileName(urlString);
                    string savePath = System.IO.Path.Combine(outputDir, fileName);

                    // Write the image to disk
                    System.IO.File.WriteAllBytes(savePath, imageBytes);
                    System.Console.WriteLine($"Saved image: {savePath}");
                }
            }

            System.Console.WriteLine("Image extraction completed.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}