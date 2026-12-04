// Filter extracted images by file extension, downloading only PNG and JPEG formats.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string htmlContent = "<html><body>" +
                    "<img src=\"https://example.com/image1.png\" />" +
                    "<img src=\"https://example.com/photo.jpg\" />" +
                    "<img src=\"https://example.com/graphic.svg\" />" +
                    "</body></html>";

                string baseUri = "about:blank";

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

                string outputDir = "ExtractedImages";
                System.IO.Directory.CreateDirectory(outputDir);

                using (System.Net.Http.HttpClient httpClient = new System.Net.Http.HttpClient())
                {
                    for (int i = 0; i < images.Length; i++)
                    {
                        Aspose.Html.Dom.Element imgElement = (Aspose.Html.Dom.Element)images[i];
                        string src = imgElement.GetAttribute("src");
                        if (string.IsNullOrEmpty(src))
                            continue;

                        Aspose.Html.Url imageUrl = new Aspose.Html.Url(src, document.BaseURI);
                        string urlString = imageUrl.ToString();

                        string extension = System.IO.Path.GetExtension(urlString);
                        if (!extension.Equals(".png", System.StringComparison.OrdinalIgnoreCase) &&
                            !extension.Equals(".jpg", System.StringComparison.OrdinalIgnoreCase) &&
                            !extension.Equals(".jpeg", System.StringComparison.OrdinalIgnoreCase))
                            continue;

                        byte[] imageBytes = httpClient.GetByteArrayAsync(urlString).GetAwaiter().GetResult();

                        string fileName = System.IO.Path.GetFileName(urlString);
                        string savePath = System.IO.Path.Combine(outputDir, fileName);
                        System.IO.File.WriteAllBytes(savePath, imageBytes);
                    }
                }

                System.Console.WriteLine("Image extraction completed.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}