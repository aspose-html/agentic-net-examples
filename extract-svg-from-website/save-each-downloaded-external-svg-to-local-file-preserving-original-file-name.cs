// Save each downloaded external SVG to a local .svg file preserving the original file name.

using System;
using System.IO;
using System.Net.Http;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Svg;

class Program
{
    static void Main()
    {
        try
        {
            // Load an HTML document (example page)
            string pageUrl = "https://example.com";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(pageUrl);

            // Find all <img> elements whose src ends with .svg
            Aspose.Html.Collections.NodeList svgElements = document.QuerySelectorAll("img[src$='.svg']");

            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "DownloadedSvgs");
            Directory.CreateDirectory(outputDir);

            using (HttpClient httpClient = new HttpClient())
            {
                for (int i = 0; i < svgElements.Length; i++)
                {
                    Aspose.Html.HTMLElement imgElement = (Aspose.Html.HTMLElement)svgElements[i];
                    string src = imgElement.GetAttribute("src");
                    if (string.IsNullOrEmpty(src))
                        continue;

                    // Resolve relative URLs against the document base URI
                    string absoluteUrl = src;
                    if (!Uri.IsWellFormedUriString(src, UriKind.Absolute))
                    {
                        absoluteUrl = new Uri(new Uri(document.BaseURI), src).ToString();
                    }

                    // Download the SVG content
                    string svgContent = httpClient.GetStringAsync(absoluteUrl).GetAwaiter().GetResult();

                    // Determine file name from URL
                    string fileName = Path.GetFileName(new Uri(absoluteUrl).AbsolutePath);
                    if (string.IsNullOrEmpty(fileName))
                        fileName = $"svg_{i}.svg";

                    string outputPath = Path.Combine(outputDir, fileName);

                    // Save the SVG content to a local file
                    File.WriteAllText(outputPath, svgContent);
                    Console.WriteLine($"Saved SVG: {outputPath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}