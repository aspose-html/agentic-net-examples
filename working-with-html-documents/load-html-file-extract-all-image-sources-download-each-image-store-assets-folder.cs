// Load an HTML file, extract all image sources, download each image, and store in assets folder.

public class Program
{
    public static void Main()
    {
        try
        {
            // Input HTML file path (create a minimal sample if it does not exist)
            string inputHtmlPath = "sample.html";
            if (!System.IO.File.Exists(inputHtmlPath))
            {
                string sampleHtml = "<html><body><img src=\"https://example.com/image1.png\"/><img src=\"image2.jpg\"/></body></html>";
                System.IO.File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Ensure output directory exists
            string outputDir = "assets";
            System.IO.Directory.CreateDirectory(outputDir);

            // Download each image
            using (System.Net.Http.HttpClient httpClient = new System.Net.Http.HttpClient())
            {
                for (int i = 0; i < images.Length; i++)
                {
                    Aspose.Html.Dom.Element imgElement = (Aspose.Html.Dom.Element)images[i];
                    string src = imgElement.GetAttribute("src");
                    if (string.IsNullOrEmpty(src))
                    {
                        continue;
                    }

                    // Resolve relative URLs against the document's base URI
                    Aspose.Html.Url imageUrl = new Aspose.Html.Url(src, document.BaseURI);
                    string urlString = imageUrl.Href;

                    // Download image bytes
                    byte[] imageBytes = httpClient.GetByteArrayAsync(urlString).GetAwaiter().GetResult();

                    // Determine file name and save path
                    string fileName = System.IO.Path.GetFileName(urlString);
                    if (string.IsNullOrEmpty(fileName))
                    {
                        fileName = "image_" + i + ".bin";
                    }
                    string savePath = System.IO.Path.Combine(outputDir, fileName);

                    // Write image to disk
                    System.IO.File.WriteAllBytes(savePath, imageBytes);
                }
            }

            System.Console.WriteLine("Images have been downloaded to the '" + outputDir + "' folder.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}