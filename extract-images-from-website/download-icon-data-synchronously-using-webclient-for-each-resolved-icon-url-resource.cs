// Download icon data synchronously using WebClient for each resolved icon URL resource.

using System;
using System.IO;
using System.Net;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";
            string outputDir = "icons";

            // Ensure output directory exists
            System.IO.Directory.CreateDirectory(outputDir);

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><img src=\"https://example.com/favicon.ico\"/></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

                using (WebClient webClient = new WebClient())
                {
                    for (int i = 0; i < images.Length; i++)
                    {
                        Aspose.Html.Dom.Element imgElement = (Aspose.Html.Dom.Element)images[i];
                        string src = imgElement.GetAttribute("src");
                        if (string.IsNullOrEmpty(src))
                            continue;

                        // Resolve relative URLs against the document's base URI
                        Aspose.Html.Url imageUrl = new Aspose.Html.Url(src, document.BaseURI.ToString());
                        string urlString = imageUrl.ToString();

                        string extension = System.IO.Path.GetExtension(urlString);
                        if (!extension.Equals(".png", System.StringComparison.OrdinalIgnoreCase) &&
                            !extension.Equals(".jpg", System.StringComparison.OrdinalIgnoreCase) &&
                            !extension.Equals(".jpeg", System.StringComparison.OrdinalIgnoreCase))
                            continue;

                        // Download the image data synchronously
                        byte[] imageBytes = webClient.DownloadData(urlString);

                        // Save the image to the output directory
                        string fileName = System.IO.Path.GetFileName(urlString);
                        string savePath = System.IO.Path.Combine(outputDir, fileName);
                        System.IO.File.WriteAllBytes(savePath, imageBytes);
                    }
                }
            }

            Console.WriteLine("Icon download completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}