// Load an HTML file, scan to list images without alt attributes, and save list in a text file.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body>" +
                                    "<img src='image1.png'>" +
                                    "<img src='image2.jpg' alt='description'>" +
                                    "<img src='image3.gif'>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            var missingAlts = new List<string>();

            foreach (Aspose.Html.Dom.Element node in images)
            {
                var img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        string src = img.GetAttribute("src");
                        missingAlts.Add(src ?? "(no src)");
                    }
                }
            }

            string outputPath = "missing_alts.txt";
            File.WriteAllLines(outputPath, missingAlts);
            Console.WriteLine($"Found {missingAlts.Count} images without alt attribute. List saved to {outputPath}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}