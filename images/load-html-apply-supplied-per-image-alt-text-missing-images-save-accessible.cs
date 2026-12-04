// Load an HTML file, apply supplied per-image alt text to missing images, and save the document with a "_accessible" suffix.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file path
            string inputPath = "sample.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                                    "<img src=\"image1.png\">" +
                                    "<img src=\"image2.jpg\" alt=\"Existing alt\">" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Mapping of image src to desired alt text
            var altMap = new System.Collections.Generic.Dictionary<string, string>();
            altMap["image1.png"] = "Description of image 1";
            altMap["image2.jpg"] = "Description of image 2";

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            foreach (Aspose.Html.Dom.Element node in images)
            {
                Aspose.Html.HTMLImageElement img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        string src = img.GetAttribute("src");
                        string autoAlt;
                        if (src != null && altMap.TryGetValue(src, out autoAlt))
                        {
                            // Use the mapped alt text
                        }
                        else
                        {
                            autoAlt = "Image";
                        }
                        img.SetAttribute("alt", autoAlt);
                    }
                }
            }

            // Build output path with "_accessible" suffix
            string outputPath = System.IO.Path.Combine(
                System.IO.Path.GetDirectoryName(inputPath) ?? "",
                System.IO.Path.GetFileNameWithoutExtension(inputPath) + "_accessible" + System.IO.Path.GetExtension(inputPath));

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}