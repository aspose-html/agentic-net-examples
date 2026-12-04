// Extract image dimensions from HTML attributes and store them alongside file metadata.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define paths
            string htmlPath = "sample.html";
            string outputPath = "image_metadata.txt";

            // Create a minimal HTML file with images
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<img src='image1.jpg' width='200' height='150' alt='First Image' />
<img src='image2.png' width='300' height='250' alt='Second Image' />
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Prepare output file
            using (var writer = new StreamWriter(outputPath, false))
            {
                // Find all <img> elements
                Aspose.Html.Collections.NodeList imgNodes = document.QuerySelectorAll("img");
                for (int i = 0; i < imgNodes.Length; i++)
                {
                    var img = (Aspose.Html.HTMLImageElement)imgNodes[i];

                    // Extract dimensions from attributes (or properties)
                    int width = (int)img.Width;
                    int height = (int)img.Height;
                    string src = img.Src;

                    // Resolve image file path (assumes relative to HTML file)
                    string imgPath = Path.Combine(Path.GetDirectoryName(htmlPath) ?? string.Empty, src);

                    // Get file metadata if the file exists
                    long fileSize = 0;
                    DateTime creationTime = DateTime.MinValue;
                    if (File.Exists(imgPath))
                    {
                        var info = new FileInfo(imgPath);
                        fileSize = info.Length;
                        creationTime = info.CreationTime;
                    }

                    // Write metadata
                    string line = $"Image: {src}, Width: {width}, Height: {height}, SizeBytes: {fileSize}, Created: {creationTime}";
                    writer.WriteLine(line);
                    Console.WriteLine(line);
                }
            }

            Console.WriteLine($"Metadata saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}