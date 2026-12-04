// Cache downloaded external SVG files locally to avoid redundant network requests.

using System;
using System.IO;
using System.Net.Http;

class Program
{
    static void Main()
    {
        try
        {
            // Input URL and output paths
            string url = "https://example.com";
            string outputPath = "output.html";
            string cacheFolder = "svgCache";

            // Ensure cache directory exists
            Directory.CreateDirectory(cacheFolder);

            // Load the HTML document from the URL
            var document = new Aspose.Html.HTMLDocument(url);

            // Find all <img> elements whose src ends with .svg
            Aspose.Html.Collections.NodeList svgElements = document.QuerySelectorAll("img[src$='.svg']");

            using (var httpClient = new HttpClient())
            {
                for (int i = 0; i < svgElements.Length; i++)
                {
                    // Cast to HTMLElement to work with attributes
                    var imgElement = (Aspose.Html.HTMLElement)svgElements[i];

                    // Get the original src attribute
                    string src = imgElement.GetAttribute("src");
                    if (string.IsNullOrEmpty(src))
                        continue;

                    // Resolve the absolute URL of the SVG
                    var absoluteUrl = new Aspose.Html.Url(src, document.BaseURI).Href;

                    // Determine a local file name for caching
                    var uri = new Uri(absoluteUrl);
                    string fileName = Path.GetFileName(uri.LocalPath);
                    if (string.IsNullOrEmpty(fileName))
                        fileName = Guid.NewGuid().ToString() + ".svg";

                    string localPath = Path.Combine(cacheFolder, fileName);

                    // Download and cache the SVG if not already cached
                    if (!File.Exists(localPath))
                    {
                        string svgContent = httpClient.GetStringAsync(absoluteUrl).Result;
                        File.WriteAllText(localPath, svgContent);
                    }

                    // Update the img src to point to the cached file
                    string fileUrl = new Uri(Path.GetFullPath(localPath)).AbsoluteUri;
                    imgElement.SetAttribute("src", fileUrl);
                }
            }

            // Save the modified HTML document
            document.Save(outputPath);

            Console.WriteLine("HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}