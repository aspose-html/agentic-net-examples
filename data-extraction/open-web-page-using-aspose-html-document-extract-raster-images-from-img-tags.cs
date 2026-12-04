// Open a web page using Aspose.HTML Document and extract raster images from <img> tags.

using System;
using System.IO;
using System.Net.Http;

class Program
{
    static void Main()
    {
        try
        {
            string pageUrl = "https://example.com";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(pageUrl))
            {
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
                using (HttpClient httpClient = new HttpClient())
                {
                    foreach (Aspose.Html.Dom.Element img in images)
                    {
                        string src = img.GetAttribute("src");
                        if (string.IsNullOrEmpty(src))
                            continue;

                        Aspose.Html.Url absoluteUrl = new Aspose.Html.Url(src, document.BaseURI);
                        byte[] data = httpClient.GetByteArrayAsync(absoluteUrl.Href).Result;

                        string fileName = Path.GetFileName(new Uri(absoluteUrl.Href).LocalPath);
                        if (string.IsNullOrEmpty(fileName))
                            fileName = Guid.NewGuid().ToString() + ".img";

                        string outputDir = "Images";
                        Directory.CreateDirectory(outputDir);
                        string outputPath = Path.Combine(outputDir, fileName);
                        File.WriteAllBytes(outputPath, data);
                        Console.WriteLine($"Image saved: {outputPath}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}