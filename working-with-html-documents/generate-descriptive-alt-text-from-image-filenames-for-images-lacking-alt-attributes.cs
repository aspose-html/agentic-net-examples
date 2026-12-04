// Generate descriptive alt text from image filenames for images lacking alt attributes.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Images without alt attributes</h1>
    <img src=""images/photo-1.jpg"">
    <img src=""images/logo.png"" alt="""">
    <img src=""images/banner-image.png"" alt=""Existing Alt"">
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Iterate over each image element
            foreach (Aspose.Html.Dom.Element node in images)
            {
                Aspose.Html.HTMLImageElement img = node as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (string.IsNullOrWhiteSpace(alt))
                    {
                        string src = img.GetAttribute("src");
                        if (!string.IsNullOrWhiteSpace(src))
                        {
                            // Extract filename without extension
                            string fileName = Path.GetFileNameWithoutExtension(src);
                            // Replace hyphens and underscores with spaces to form a readable description
                            string autoAlt = fileName.Replace("-", " ").Replace("_", " ");
                            // Set the generated alt attribute
                            img.SetAttribute("alt", autoAlt);
                        }
                    }
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine("Processing completed. Modified file saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}