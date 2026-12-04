// Load an HTML file, count images and missing alt text, and write the counts to a text file.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "image_counts.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src='image1.png' alt='First image' />
    <img src='image2.png' />
    <img src='image3.png' alt='' />
    <img src='image4.png' alt='Fourth image' />
</body>
</html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <img> elements
            var images = document.GetElementsByTagName("img");

            int totalImages = images.Length;
            int missingAltCount = 0;

            foreach (Aspose.Html.Dom.Element node in images)
            {
                var img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        missingAltCount++;
                    }
                }
            }

            // Write the counts to a text file
            string result = $"Total images: {totalImages}{System.Environment.NewLine}Images missing alt text: {missingAltCount}";
            System.IO.File.WriteAllText(outputPath, result);

            System.Console.WriteLine("Image analysis completed successfully.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}